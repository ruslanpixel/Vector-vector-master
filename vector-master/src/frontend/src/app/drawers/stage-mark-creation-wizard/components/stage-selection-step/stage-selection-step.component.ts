import { ChangeDetectionStrategy, Component, OnDestroy } from '@angular/core';
import { FormControl, Validators } from '@angular/forms';
import { ProjectStagesTree, TreeMetadata } from '@app/declarations';
import { MasterStageMarkModel } from '@app/declarations/models/master-stage-mark.model';
import { isNonEmptyArray, isNullOrUndefined } from '@app/functions';
import { stringFilterPredicate } from '@app/functions/string-filter-predicate.function';
import { arrayLengthValidator } from '@app/functions/validators/array-length.validator';
import { HierarchicalTreeNode } from '@app/shared/components/tree-selector-universal/tree-selector-universal.component';
import { MasterStageMarkActions } from '@app/stores';
import { Store } from '@ngxs/store';
import { BehaviorSubject, combineLatest, Observable, Subscription } from 'rxjs';
import { distinctUntilKeyChanged, map, startWith } from 'rxjs/operators';

import { StageMarkCreationWizardService } from '../../services';

@Component({
  selector: 'app-stage-selection-step',
  templateUrl: './stage-selection-step.component.html',
  styleUrls: ['./stage-selection-step.component.scss'],
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class StageSelectionStepComponent implements OnDestroy {
  private readonly masterStageMark$: Observable<MasterStageMarkModel> = this.stageMarkCreationWizardService
    .masterStageMark$;

  private readonly originalStagesTree$: Observable<
    HierarchicalTreeNode<TreeMetadata>[]
  > = this.stageMarkCreationWizardService.originalStagesTree$.pipe(
    map((stagesTree: ProjectStagesTree[]) =>
      stagesTree.map(StageSelectionStepComponent.createProjectStagesHierarchicalTreeNode)
    )
  );

  private readonly filterValue$: BehaviorSubject<string> = new BehaviorSubject('');

  public readonly selectedStageControl: FormControl = new FormControl(
    [],
    [Validators.required, arrayLengthValidator(0)]
  );

  public readonly stagesTree$: Observable<HierarchicalTreeNode<TreeMetadata>[]> = combineLatest([
    this.originalStagesTree$,
    this.filterValue$
  ]).pipe(
    map(([treeNodes, filterValue]: [HierarchicalTreeNode<TreeMetadata>[], string]) =>
      StageSelectionStepComponent.filterProjectStagesTree(treeNodes, filterValue)
    ),
    startWith([])
  );
  public readonly stagesEmpty$: Observable<boolean> = this.stagesTree$.pipe(map(stages => !isNonEmptyArray(stages)));

  private readonly subscription: Subscription = new Subscription();

  constructor(
    private readonly stageMarkCreationWizardService: StageMarkCreationWizardService,
    private readonly store: Store
  ) {
    this.setSelectedStage();
    this.onStageSelect();
  }

  public setFilterValue(filterValue: string): void {
    this.filterValue$.next(filterValue);
  }

  public ngOnDestroy(): void {
    this.subscription.unsubscribe();
  }

  private setSelectedStage(): void {
    this.subscription.add(
      this.masterStageMark$
        .pipe(distinctUntilKeyChanged('projectId'))
        .subscribe((masterStageMark: MasterStageMarkModel) => {
          this.selectedStageControl.setValue(
            isNullOrUndefined(masterStageMark.stageId) ? [] : [masterStageMark.stageId]
          );
        })
    );
  }

  private onStageSelect(): void {
    this.subscription.add(
      this.selectedStageControl.valueChanges.subscribe((selectedStageId: string[]) =>
        this.store.dispatch(
          new MasterStageMarkActions.SetStageId(isNonEmptyArray(selectedStageId) ? selectedStageId[0] : null)
        )
      )
    );
  }

  private static createProjectStagesHierarchicalTreeNode(node: ProjectStagesTree): HierarchicalTreeNode<TreeMetadata> {
    return {
      id: node.id,
      metadata: {
        title: node.name,
        description: null,
        isMark: false
      },
      expandedDefault: false,
      hasCheckbox: true,
      isDeactivated: false,
      children: node.children.map(StageSelectionStepComponent.createProjectStagesHierarchicalTreeNode)
    };
  }

  private static filterProjectStagesTree(
    tree: HierarchicalTreeNode<TreeMetadata>[],
    filterValue: string
  ): HierarchicalTreeNode<TreeMetadata>[] {
    return tree.reduce(
      (filteredTree: HierarchicalTreeNode<TreeMetadata>[], node: HierarchicalTreeNode<TreeMetadata>) => {
        const children: HierarchicalTreeNode<TreeMetadata>[] = StageSelectionStepComponent.filterProjectStagesTree(
          node.children,
          filterValue
        );

        const isFilterValueEmpty: boolean = filterValue === '';
        const hasChildren: boolean = children.length > 0;

        const satisfiesTheFilter: boolean = hasChildren || stringFilterPredicate(filterValue, node.metadata.title);

        if (satisfiesTheFilter) {
          filteredTree.push({
            ...node,
            expandedDefault: !isFilterValueEmpty && satisfiesTheFilter,
            isDeactivated: false,
            children
          });
        }

        return filteredTree;
      },
      []
    );
  }
}
