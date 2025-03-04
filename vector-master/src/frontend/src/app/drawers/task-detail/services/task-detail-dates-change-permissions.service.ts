import { Injectable } from '@angular/core';
import {
  AcceptStatus,
  PermissionName,
  PermissionType,
  TaskDateModel,
  TaskDetailModel,
  TaskStatus
} from '@app/declarations';
import { dateClearTime, getPermissionString, isNullOrUndefined } from '@app/functions';
import { CurrentUserState, TaskDetailState } from '@app/stores';
import { Store } from '@ngxs/store';
import { isAfter, isBefore, startOfMonth, subDays } from 'date-fns';
import { BehaviorSubject, combineLatest, Observable } from 'rxjs';
import { map } from 'rxjs/operators';

@Injectable()
export class TaskDetailDatesChangePermissionsService {
  public readonly selectedUserTaskId$: BehaviorSubject<string> = new BehaviorSubject(null);

  private readonly taskDetail$: Observable<TaskDetailModel> = this.store.select(TaskDetailState);

  private readonly currentUserId$: Observable<string> = this.store.select(CurrentUserState.userId());

  private readonly hasTaskActualTimePermission$: Observable<boolean> = this.store.select(
    CurrentUserState.hasTargetPermission(
      getPermissionString(PermissionName.TaskActualTime, PermissionType.EditOnlyMine)
    )
  );

  private readonly hasTaskDateStatusEditPermission$: Observable<boolean> = this.store.select(
    CurrentUserState.hasTargetPermission(
      getPermissionString(PermissionName.TaskDateStatus, PermissionType.EditOnlyMyTeams)
    )
  );

  constructor(private readonly store: Store) {}
  public canSetActualTime(taskDate: TaskDateModel): Observable<boolean> {
    return combineLatest([
      this.taskDetail$,
      this.currentUserId$,
      this.hasTaskActualTimePermission$,
      this.selectedUserTaskId$
    ]).pipe(
      map(
        ([taskDetail, currentUserId, canEditActualTime, selectedUserTaskId]: [
          TaskDetailModel,
          string,
          boolean,
          string
        ]) => {
          const now: Date = dateClearTime(new Date());
          const isFuture: boolean = isAfter(taskDate.date, now);
          const isPreviousMonth: boolean = isBefore(taskDate.date, startOfMonth(subDays(now, 5)));
          const taskIsNotAccepted: boolean = taskDate.status !== AcceptStatus.Accepted;
          const taskIsNotNew: boolean = taskDetail.taskAggregateStatus !== TaskStatus.New;
          const currentUserIsTaskPerformer: boolean = !isNullOrUndefined(taskDetail.performer)
            ? currentUserId === taskDetail.performer.userId
            : false;
          const isDetachedUserTaskDate: boolean = selectedUserTaskId !== taskDetail.performer?.userTaskId;

          return (
            canEditActualTime &&
            !isFuture &&
            !isPreviousMonth &&
            taskIsNotAccepted &&
            currentUserIsTaskPerformer &&
            taskIsNotNew &&
            !isDetachedUserTaskDate
          );
        }
      )
    );
  }

  public canChangeStatus(taskDate: TaskDateModel): Observable<boolean> {
    return combineLatest([this.taskDetail$, this.hasTaskDateStatusEditPermission$, this.selectedUserTaskId$]).pipe(
      map(([taskDetail, canEditStatus, selectedUserTaskId]: [TaskDetailModel, boolean, string]) => {
        const now: Date = dateClearTime(new Date());
        const isFuture: boolean = isAfter(taskDate.date, now);
        const taskIsNotNew: boolean = taskDetail.taskAggregateStatus !== TaskStatus.New;
        const isDetachedUserTaskDate: boolean = selectedUserTaskId !== taskDetail.performer?.userTaskId;

        return canEditStatus && !isFuture && taskIsNotNew && !isDetachedUserTaskDate;
      })
    );
  }
}
