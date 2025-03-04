import { ChangeDetectionStrategy, Component, Inject, OnDestroy } from '@angular/core';
import { DRAWER_DATA_TOKEN } from '@app/constants';
import { checklistRoleToUserRoleMap } from '@app/constants/checklist-role-map.const';
import { PermissionName, PermissionType, TaskDetailDrawerData, TaskDetailModel } from '@app/declarations';
import { DrawerRef } from '@app/declarations/classes/common';
import { TaskDetailTab } from '@app/declarations/enums/task-detail-tab.enum';
import { TaskStatus } from '@app/declarations/enums/task-status.enum';
import { UserRole } from '@app/declarations/enums/user-role.enum';
import { TaskDetailService } from '@app/drawers/task-detail/services/task-detail.service';
import { filterNotNil, getPermissionString, isNonEmptyArray, isNullOrUndefined } from '@app/functions';
import { CurrentUserState } from '@app/stores';
import { TaskDetailActions, TaskDetailState } from '@app/stores/task-detail';
import { Store } from '@ngxs/store';
import { BehaviorSubject, combineLatest, Observable } from 'rxjs';
import { map, shareReplay } from 'rxjs/operators';

import { TaskDetailHistoryStorageService } from './services/task-detail-history-storage.service';

@Component({
  selector: 'app-task-detail',
  templateUrl: './task-detail.component.html',
  styleUrls: ['./task-detail.component.scss'],
  providers: [TaskDetailHistoryStorageService],
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class TaskDetailComponent implements OnDestroy {
  public readonly selectedTabIndex$: BehaviorSubject<TaskDetailTab> = new BehaviorSubject(TaskDetailTab.Info);

  public readonly taskDetailTab: typeof TaskDetailTab = TaskDetailTab;
  public checklistIsAvailable$: Observable<boolean>;
  public readonly isLoading$: Observable<boolean> = this.taskDetailService.isLoading$;

  private readonly task$: Observable<TaskDetailModel> = this.store
    .select(TaskDetailState)
    .pipe(filterNotNil(), shareReplay(1));

  public readonly hasTaskDetailData$: Observable<boolean> = this.task$.pipe(
    map((task: TaskDetailModel) => !isNullOrUndefined(task))
  );

  public readonly isTaskDatesAvailable$: Observable<boolean> = combineLatest([
    this.store.select(
      CurrentUserState.hasTargetPermission(getPermissionString(PermissionName.TaskDates, PermissionType.Read))
    ),
    this.task$
  ]).pipe(
    map(
      ([hasTargetRoles, task]: [boolean, TaskDetailModel]) =>
        hasTargetRoles && (!isNullOrUndefined(task.performer) || isNonEmptyArray(task.detachedPerformers))
    )
  );

  private readonly checklistAllowedStatuses: TaskStatus[] = [TaskStatus.InReview, TaskStatus.Decline];

  constructor(
    @Inject(DrawerRef) private readonly drawerRef: DrawerRef,
    @Inject(DRAWER_DATA_TOKEN) public readonly data: TaskDetailDrawerData,
    private readonly taskDetailService: TaskDetailService,
    private readonly store: Store
  ) {
    if (!isNullOrUndefined(this.data.taskId)) {
      this.store.dispatch(new TaskDetailActions.GetDetails(this.data.taskId));
    }
    if (!isNullOrUndefined(this.data.tab)) {
      this.selectedTabIndex$.next(this.data.tab);
    }

    this.taskDetailService.canGlobalEdit = this.data.canEdit;

    const userRoles: UserRole[] = Array.from(checklistRoleToUserRoleMap).map(([_, userRole]) => userRole);

    this.checklistIsAvailable$ = combineLatest([
      this.store.select(CurrentUserState.hasTargetRole(...userRoles)),
      this.store.select(CurrentUserState.userId()),
      this.taskDetailService.taskDetail$.pipe(filterNotNil()),
      this.taskDetailService.checklistIterations$
    ]).pipe(
      map(([hasTargetRoles, currentUserId, task, checklistIterations]) => {
        const currentUserIsPerformer: boolean = currentUserId === task.performer?.userId;
        const userCanUseChecklist: boolean = hasTargetRoles || currentUserIsPerformer;
        const taskHasAvailableeForChecklistStatus: boolean = this.checklistAllowedStatuses.includes(
          task.taskAggregateStatus
        );
        const checklistIsAvailable: boolean = userCanUseChecklist && taskHasAvailableeForChecklistStatus;

        const hasIterationsIfSstatusDone: boolean =
          task.taskAggregateStatus === TaskStatus.Done && checklistIterations.length > 0;
        const isTaskDetached: boolean = isNullOrUndefined(this.data.isDetached) ? false : this.data.isDetached;

        return (checklistIsAvailable || hasIterationsIfSstatusDone) && !isTaskDetached;
      })
    );
  }

  public ngOnDestroy(): void {
    this.store.dispatch(new TaskDetailActions.Reset());
  }

  public close(): void {
    this.drawerRef.close();
  }

  public selectTabIndex(index: number): void {
    this.selectedTabIndex$.next(index);
    this.data.filters = null;
  }
}
