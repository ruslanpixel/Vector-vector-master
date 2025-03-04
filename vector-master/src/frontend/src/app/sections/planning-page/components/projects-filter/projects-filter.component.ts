import {
  AfterViewInit,
  ChangeDetectionStrategy,
  Component,
  Input,
  OnDestroy,
  ViewChild,
  ViewEncapsulation
} from '@angular/core';
import {
  PlanningFilterModel,
  PlanningValidFilterProjectValueModel,
  PlanningValidFilterValuesModel,
  TreeNode,
  ValuePair
} from '@app/declarations';
import { TreeComponent } from '@app/features/tree/components/tree/tree.component';
import { distinctUntilSerializedChanged, filterNotNil, isNullOrUndefined, stringFilterPredicate } from '@app/functions';
import { PlanningAvailableFilterValuesState, PlanningFilterActions, PlanningFilterState } from '@app/stores';
import { Store } from '@ngxs/store';
import { BehaviorSubject, combineLatest, Observable, Subscription } from 'rxjs';
import { distinctUntilChanged, map, take } from 'rxjs/operators';

import { PlanningRowsService } from '../../services/planning-rows.service';

interface TreeNodeData {
  type: 'project' | 'stage';
  data: PlanningValidFilterProjectValueModel | ValuePair;
}

@Component({
  selector: 'app-projects-filter',
  templateUrl: './projects-filter.component.html',
  styleUrls: ['./projects-filter.component.scss'],
  encapsulation: ViewEncapsulation.Emulated,
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class ProjectsFilterComponent implements AfterViewInit, OnDestroy {
  @ViewChild(TreeComponent) public tree: TreeComponent<TreeNodeData>;
  @Input() public filterName: string = '';

  public readonly selectedProjectIdsSet: Set<string> = new Set<string>();
  public readonly selectedStagesIdsSet: Set<string> = new Set<string>();

  private readonly filter$: Observable<PlanningFilterModel> = this.store
    .select(PlanningFilterState)
    .pipe(filterNotNil(), distinctUntilSerializedChanged());

  private readonly projectsData$: Observable<PlanningValidFilterProjectValueModel[]> = this.store
    .select(PlanningAvailableFilterValuesState)
    .pipe(
      filterNotNil(),
      map((planningValidFilterValues: PlanningValidFilterValuesModel) => planningValidFilterValues.projects)
    );

  private readonly filterValue$: BehaviorSubject<string> = new BehaviorSubject('');

  public readonly filteredProjectsTree$: Observable<PlanningValidFilterProjectValueModel[]> = combineLatest([
    this.projectsData$,
    this.filterValue$
  ]).pipe(
    filterNotNil(),
    map(([projectsData, filterValue]: [PlanningValidFilterProjectValueModel[], string]) =>
      this.filterProjects(projectsData, filterValue)
    )
  );

  public readonly treeDataSource$: Observable<TreeNode<TreeNodeData>[]> = this.filteredProjectsTree$.pipe(
    map(ProjectsFilterComponent.convertProjectsToTreeNodes)
  );

  private readonly subscription: Subscription = new Subscription();

  constructor(private readonly planningRowsService: PlanningRowsService, private readonly store: Store) {
    this.subscription.add(this.handleProjectSelectedValues()).add(this.handleStageSelectedValues());
  }

  public ngAfterViewInit(): void {
    this.subscription.add(this.expandSelectedStageParents());
  }
  public ngOnDestroy(): void {
    this.subscription.unsubscribe();
  }

  public setFilterValue(filterValue: string): void {
    this.filterValue$.next(filterValue);
  }

  public toggleProjectIdItem(projectId: string): void {
    if (!this.selectedProjectIdsSet.has(projectId)) {
      this.selectedProjectIdsSet.add(projectId);
      this.updatePlanningFilters(Array.from(this.selectedProjectIdsSet.values()), 'projectIds');
      return;
    }
    this.selectedProjectIdsSet.delete(projectId);
    const selectedIds: string[] = Array.from(this.selectedProjectIdsSet.values());
    this.updatePlanningFilters(this.selectedProjectIdsSet.size === 0 ? null : selectedIds, 'projectIds');
  }

  public toggleStageIdItem(stageId: string): void {
    if (!this.selectedStagesIdsSet.has(stageId)) {
      this.selectedStagesIdsSet.add(stageId);
      this.updatePlanningFilters(Array.from(this.selectedStagesIdsSet.values()), 'stageIds');
      return;
    }
    this.selectedStagesIdsSet.delete(stageId);
    const selectedIds: string[] = Array.from(this.selectedStagesIdsSet.values());
    this.updatePlanningFilters(this.selectedStagesIdsSet.size === 0 ? null : selectedIds, 'stageIds');
  }

  private filterProjects(
    projects: PlanningValidFilterProjectValueModel[],
    filterValue: string
  ): PlanningValidFilterProjectValueModel[] {
    return projects.reduce(
      (filteredProject: PlanningValidFilterProjectValueModel[], node: PlanningValidFilterProjectValueModel) => {
        const filteredStages: ValuePair[] = node.stages.filter((stage: ValuePair) =>
          stringFilterPredicate(filterValue, stage.value)
        );

        const isFilterValueEmpty: boolean = filterValue === '';
        const hasFilteredStages: boolean = filteredStages.length > 0;
        const isNamePredicated: boolean = stringFilterPredicate(filterValue, node.name);
        const isCodePredicated: boolean = stringFilterPredicate(filterValue, node.code);

        const satisfiesTheFilter: boolean = hasFilteredStages || isNamePredicated || isCodePredicated;

        if (satisfiesTheFilter) {
          filteredProject.push({
            ...node,
            stages: isFilterValueEmpty ? node.stages : filteredStages
          });
        }

        return filteredProject;
      },
      []
    );
  }

  private updatePlanningFilters(value: string[], key: keyof PlanningFilterModel): void {
    this.planningRowsService.isLoading$.next(true);
    this.store.dispatch(new PlanningFilterActions.Update(value, key));
  }

  private handleProjectSelectedValues(): Subscription {
    return this.filter$
      .pipe(
        map((planningFilters: PlanningFilterModel) => planningFilters.projectIds),
        distinctUntilChanged()
      )
      .subscribe((projectIds: string[]) => {
        if (isNullOrUndefined(projectIds)) {
          this.selectedProjectIdsSet.clear();
          return;
        }

        for (const projectId of projectIds) {
          this.selectedProjectIdsSet.add(projectId);
        }
      });
  }

  private handleStageSelectedValues(): Subscription {
    return this.filter$
      .pipe(
        map((planningFilters: PlanningFilterModel) => planningFilters.stageIds),
        distinctUntilChanged()
      )
      .subscribe((stageIds: string[]) => {
        if (isNullOrUndefined(stageIds)) {
          this.selectedStagesIdsSet.clear();
          return;
        }

        if (!isNullOrUndefined(stageIds)) {
          for (const stageId of stageIds) {
            this.selectedStagesIdsSet.add(stageId);
          }
        }
      });
  }

  private expandSelectedStageParents(): Subscription {
    return this.tree.dataRendered$
      .pipe(take(1))
      .subscribe(() =>
        this.selectedStagesIdsSet.forEach((selectedStagesId: string) =>
          this.tree.expandWithParentsById(selectedStagesId)
        )
      );
  }

  private static convertProjectsToTreeNodes(
    projects: PlanningValidFilterProjectValueModel[]
  ): TreeNode<TreeNodeData>[] {
    return projects.map((project: PlanningValidFilterProjectValueModel) => {
      const childStageNodes: TreeNode<TreeNodeData>[] = ProjectsFilterComponent.convertStagesToTreeNodes(
        project.stages,
        project.id
      );

      return {
        id: project.id,
        parentId: null,
        name: project.name,
        data: {
          type: 'project',
          data: project
        },
        children: childStageNodes
      };
    });
  }

  private static convertStagesToTreeNodes(stages: ValuePair[], parentId: string): TreeNode<TreeNodeData>[] {
    return stages.map((stage: ValuePair) => {
      return {
        id: stage.id,
        parentId,
        name: stage.value,
        data: {
          type: 'stage',
          data: stage
        },
        children: []
      };
    });
  }
}
