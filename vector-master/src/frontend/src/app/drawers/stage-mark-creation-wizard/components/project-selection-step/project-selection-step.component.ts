import { ChangeDetectionStrategy, Component, OnDestroy } from '@angular/core';
import { FormControl, Validators } from '@angular/forms';
import { ProjectModel, TreeMetadata } from '@app/declarations';
import { MasterStageMarkModel } from '@app/declarations/models/master-stage-mark.model';
import { isNonEmptyArray, isNullOrUndefined } from '@app/functions';
import { stringFilterPredicate } from '@app/functions/string-filter-predicate.function';
import { arrayLengthValidator } from '@app/functions/validators/array-length.validator';
import { ProjectsRequestsService } from '@app/services/requests';
import { HierarchicalTreeNode } from '@app/shared/components/tree-selector-universal/tree-selector-universal.component';
import { MasterStageMarkActions } from '@app/stores';
import { Store } from '@ngxs/store';
import { BehaviorSubject, combineLatest, Observable, Subscription } from 'rxjs';
import { filter, first, map, shareReplay, startWith } from 'rxjs/operators';

import { StageMarkCreationWizardService } from '../../services';

@Component({
  selector: 'app-project-selection-step',
  templateUrl: './project-selection-step.component.html',
  styleUrls: ['./project-selection-step.component.scss'],
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class ProjectSelectionStepComponent implements OnDestroy {
  private readonly masterStageMark$: Observable<MasterStageMarkModel> = this.stageMarkCreationWizardService
    .masterStageMark$;

  private readonly filterValue$: BehaviorSubject<string> = new BehaviorSubject('');
  public readonly selectedProjectControl: FormControl = new FormControl(
    [],
    [Validators.required, arrayLengthValidator(0)]
  );

  private readonly projectsTree$: Observable<
    HierarchicalTreeNode<TreeMetadata>[]
  > = this.projectsRequestsService.getAll().pipe(
    map((projects: ProjectModel[]) => projects.map(ProjectSelectionStepComponent.createProjectsHierarchicalTreeNode)),
    startWith([]),
    shareReplay(1)
  );

  public readonly filteredProjectsTree$: Observable<HierarchicalTreeNode<TreeMetadata>[]> = combineLatest([
    this.projectsTree$,
    this.filterValue$
  ]).pipe(
    map(([projects, filterValue]: [HierarchicalTreeNode<TreeMetadata>[], string]) =>
      ProjectSelectionStepComponent.filterProjectsTree(projects, filterValue)
    ),
    startWith([]),
    shareReplay(1)
  );

  private readonly subscription: Subscription = new Subscription();

  constructor(
    private readonly projectsRequestsService: ProjectsRequestsService,
    private readonly stageMarkCreationWizardService: StageMarkCreationWizardService,
    private readonly store: Store
  ) {
    this.setSelectedProject();
    this.onProjectSelect();
  }

  public setFilterValue(filterValue: string): void {
    this.filterValue$.next(filterValue);
  }

  public ngOnDestroy(): void {
    this.subscription.unsubscribe();
  }

  private setSelectedProject(): void {
    this.subscription.add(
      this.masterStageMark$
        .pipe(
          first(),
          filter((masterStageMark: MasterStageMarkModel) => !isNullOrUndefined(masterStageMark.projectId))
        )
        .subscribe((masterStageMark: MasterStageMarkModel) =>
          this.selectedProjectControl.setValue([masterStageMark.projectId])
        )
    );
  }
  private onProjectSelect(): void {
    this.subscription.add(
      this.selectedProjectControl.valueChanges
        .pipe(filter(value => !isNullOrUndefined(value)))
        .subscribe((selectedProjectId: string[]) =>
          this.store.dispatch(
            new MasterStageMarkActions.SetProjectId(isNonEmptyArray(selectedProjectId) ? selectedProjectId[0] : null)
          )
        )
    );
  }
  private static createProjectsHierarchicalTreeNode(node: ProjectModel): HierarchicalTreeNode<TreeMetadata> {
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
      children: []
    };
  }

  private static filterProjectsTree(
    tree: HierarchicalTreeNode<TreeMetadata>[],
    filterValue: string
  ): HierarchicalTreeNode<TreeMetadata>[] {
    return tree.reduce(
      (filteredTree: HierarchicalTreeNode<TreeMetadata>[], node: HierarchicalTreeNode<TreeMetadata>) => {
        const satisfiesTheFilter: boolean = stringFilterPredicate(filterValue, node.metadata.title);

        if (satisfiesTheFilter) {
          filteredTree.push({
            ...node,
            isDeactivated: false
          });
        }

        return filteredTree;
      },
      []
    );
  }
}
