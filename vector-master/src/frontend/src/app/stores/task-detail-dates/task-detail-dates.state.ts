import { Injectable } from '@angular/core';
import { VOID } from '@app/constants';
import {
  AcceptStatus,
  ChangeMultipleDayStatusModel,
  TaskDateModel,
  TaskDatesModel,
  TaskDateWithDaysOffset,
  TaskDetailModel
} from '@app/declarations';
import { dateClearTime, isNullOrUndefined, mapToVoid, parseDateFromBackend, tapError } from '@app/functions';
import { TasksRequestsService, UserTasksRequestsService } from '@app/services';
import { Action, createSelector, State, StateContext, Store } from '@ngxs/store';
import { differenceInDays, isSameDay } from 'date-fns';
import { Observable, of } from 'rxjs';
import { switchMap, tap } from 'rxjs/operators';

import { PlanningDataActions } from '../planning-data/planning-data.actions';
import { PlanningLegendActions } from '../planning-legend/planning-legend.actions';
import { TaskCardsActions } from '../task-cards/task-cards.actions';
import { TaskDetailState } from '../task-detail/task-detail.state';
import { TaskDetailDatesActions } from './task-detail-dates.actions';

@State<TaskDatesModel>({
  name: 'TaskDetailDates',
  defaults: null
})
@Injectable()
export class TaskDetailDatesState {
  constructor(
    private readonly store: Store,
    private readonly tasksRequestsService: TasksRequestsService,
    private readonly userTasksRequestsService: UserTasksRequestsService
  ) {}

  @Action(TaskDetailDatesActions.Get)
  public get(context: StateContext<TaskDatesModel>, actionPayload: TaskDetailDatesActions.Get): Observable<void> {
    return this.tasksRequestsService.getDates(actionPayload.taskId, actionPayload.userTaskId).pipe(
      tap((taskDates: TaskDatesModel) => {
        const taskDatesWithConvertedDates: TaskDatesModel = {
          dates: taskDates.dates.map((taskDate: TaskDateModel) => ({
            ...taskDate,
            date: dateClearTime(parseDateFromBackend(taskDate.date))
          }))
        };
        context.setState(taskDatesWithConvertedDates);
      }),
      mapToVoid()
    );
  }

  @Action(TaskDetailDatesActions.SetDaysStatus)
  public setDaysStatus(
    context: StateContext<TaskDatesModel>,
    actionPayload: TaskDetailDatesActions.SetDaysStatus
  ): Observable<void> {
    const taskDates: TaskDatesModel = context.getState();

    const updatedTaskDates: TaskDateModel[] = actionPayload.dates.map((date: Date) => {
      const targetTaskDate: TaskDateModel = taskDates.dates.find((taskDate: TaskDateModel) =>
        isSameDay(taskDate.date, date)
      );
      if (!isNullOrUndefined(targetTaskDate)) {
        return {
          ...targetTaskDate,
          status: actionPayload.newStatus
        };
      }

      return {
        date,
        plannedMinutes: 0,
        actualMinutes: 0,
        status: actionPayload.newStatus,
        commentsCount: 0
      };
    });

    const taskDatesWithoutUpdatedDates: TaskDateModel[] = taskDates.dates.filter(
      (taskDate: TaskDateModel) => !actionPayload.dates.some((date: Date) => isSameDay(taskDate.date, date))
    );

    context.setState({
      dates: [...taskDatesWithoutUpdatedDates, ...updatedTaskDates]
    });

    return this.store.selectOnce(TaskDetailState).pipe(
      switchMap((taskDetail: TaskDetailModel) => {
        const changeMultipleDayStatusData: ChangeMultipleDayStatusModel = {
          userId: taskDetail.performer.userId,
          taskId: taskDetail.taskId,
          userTaskId: taskDetail.performer.userTaskId,
          status: actionPayload.newStatus,
          days: actionPayload.dates
        };
        return this.userTasksRequestsService.postMultipleStatus(changeMultipleDayStatusData).pipe(
          tapError(() => {
            context.setState(taskDates);
          }),
          tap(() => context.dispatch(new PlanningDataActions.SetDaysStatus(changeMultipleDayStatusData, false)))
        );
      }),
      switchMap(() =>
        this.store.selectOnce(TaskDetailState).pipe(
          switchMap((taskDetail: TaskDetailModel) => {
            const deltaDatesInDeclinedStatus: number = TaskDetailDatesState.getDatesInDeclinedStatusDelta(
              actionPayload.dates,
              actionPayload.newStatus,
              taskDates
            );

            const modifiedDatesWithPreviousNewStatus: TaskDateModel[] = actionPayload.dates.map((date: Date) => {
              return taskDates.dates.find(
                (taskDate: TaskDateModel) =>
                  isSameDay(taskDate.date, date) &&
                  taskDate.status === AcceptStatus.New &&
                  actionPayload.newStatus !== AcceptStatus.New
              );
            });

            const deltaDatesInNewStatus: number =
              taskDetail.datesInNewStatusCount - modifiedDatesWithPreviousNewStatus.length;

            return context.dispatch([
              new TaskCardsActions.UpdateDatesInDeclinedStatusCount(
                taskDetail.performer.userTaskId,
                deltaDatesInDeclinedStatus
              ),
              new PlanningLegendActions.UpdateUserTaskDatesInNewStatusCount(taskDetail.taskId, deltaDatesInNewStatus)
            ]);
          })
        )
      ),
      mapToVoid()
    );
  }

  @Action(TaskDetailDatesActions.SetActualTime)
  public setActualTime(
    context: StateContext<TaskDatesModel>,
    actionPayload: TaskDetailDatesActions.SetActualTime
  ): Observable<void> {
    const taskDates: TaskDatesModel = context.getState();
    let deltaMinutes: number = 0;

    const updatedTaskDates: TaskDateModel[] = actionPayload.data.days.map((date: Date) => {
      const targetTaskDate: TaskDateModel = taskDates.dates.find((taskDate: TaskDateModel) =>
        isSameDay(taskDate.date, date)
      );
      if (!isNullOrUndefined(targetTaskDate)) {
        deltaMinutes = actionPayload.data.minutes - targetTaskDate.actualMinutes;
        return {
          ...targetTaskDate,
          actualMinutes: actionPayload.data.minutes,
          status: AcceptStatus.Fixed
        };
      }

      deltaMinutes = actionPayload.data.minutes;
      return {
        date,
        plannedMinutes: 0,
        actualMinutes: actionPayload.data.minutes,
        status: AcceptStatus.Fixed,
        commentsCount: 0
      };
    });

    return this.store.selectOnce(TaskDetailState).pipe(
      switchMap((taskDetail: TaskDetailModel) => {
        const taskDatesWithoutUpdatedDates: TaskDateModel[] = taskDates.dates.filter(
          (taskDate: TaskDateModel) => !actionPayload.data.days.some((date: Date) => isSameDay(taskDate.date, date))
        );

        context.setState({
          dates: [...taskDatesWithoutUpdatedDates, ...updatedTaskDates]
        });
        context.dispatch(new TaskCardsActions.UpdateTotalActualTime(taskDetail.performer.userTaskId, deltaMinutes));
        context.dispatch(
          new PlanningDataActions.SetActualMinutes(
            taskDetail.taskId,
            taskDetail.performer.userTaskId,
            actionPayload.data.days,
            deltaMinutes
          )
        );

        return this.userTasksRequestsService.postActualTimeMultiple(actionPayload.data).pipe(
          tapError(() => {
            context.dispatch(
              new TaskCardsActions.UpdateTotalActualTime(taskDetail.performer.userTaskId, -deltaMinutes)
            );
            context.dispatch(
              new PlanningDataActions.SetActualMinutes(
                taskDetail.taskId,
                taskDetail.performer.userTaskId,
                actionPayload.data.days,
                -deltaMinutes
              )
            );
            context.setState(taskDates);
          }),
          tap(() => {
            const deltaDatesInDeclinedStatus: number = TaskDetailDatesState.getDatesInDeclinedStatusDelta(
              actionPayload.data.days,
              AcceptStatus.Fixed,
              taskDates
            );

            return context.dispatch(
              new TaskCardsActions.UpdateDatesInDeclinedStatusCount(
                taskDetail.performer.userTaskId,
                deltaDatesInDeclinedStatus
              )
            );
          }),
          mapToVoid()
        );
      })
    );
  }

  @Action(TaskDetailDatesActions.SetCommentsCount)
  public setCommentsCount(
    context: StateContext<TaskDatesModel>,
    actionPayload: TaskDetailDatesActions.SetCommentsCount
  ): Observable<void> {
    const taskDates: TaskDatesModel = context.getState();
    if (isNullOrUndefined(taskDates)) {
      return of(VOID);
    }

    let targetTaskDateFound: boolean = false;
    const updatedTaskDates: TaskDateModel[] = taskDates.dates.map((taskDate: TaskDateModel) => {
      if (!isSameDay(taskDate.date, actionPayload.date)) {
        return taskDate;
      }

      targetTaskDateFound = true;
      return {
        ...taskDate,
        commentsCount: actionPayload.commentsCount
      };
    });

    if (targetTaskDateFound) {
      context.setState({ dates: updatedTaskDates });
      return of(VOID);
    }
    const newDate: TaskDateModel = {
      date: actionPayload.date,
      plannedMinutes: 0,
      actualMinutes: 0,
      status: AcceptStatus.New,
      commentsCount: actionPayload.commentsCount
    };
    context.setState({ dates: [...taskDates.dates, newDate] });
    return of(VOID);
  }

  @Action(TaskDetailDatesActions.Clear)
  public clear(context: StateContext<TaskDatesModel>): Observable<void> {
    context.setState(null);
    return of(VOID);
  }

  public static getWithDaysOffset(): (taskDates: TaskDatesModel) => TaskDateWithDaysOffset[] {
    return createSelector([TaskDetailDatesState], (taskDates: TaskDatesModel) => {
      if (isNullOrUndefined(taskDates)) {
        return null;
      }
      return taskDates.dates.map((taskDate: TaskDateModel) => {
        const now: Date = dateClearTime(new Date());
        const date: Date = dateClearTime(taskDate.date);
        const daysOffset: number = differenceInDays(date, now);

        return {
          ...taskDate,
          date,
          daysOffset
        };
      });
    });
  }

  private static getDatesInDeclinedStatusDelta(
    modifiedDates: Date[],
    newStatus: AcceptStatus,
    taskDates: TaskDatesModel
  ): number {
    return modifiedDates
      .map((date: Date) => {
        const targetTaskDate: TaskDateModel = taskDates.dates.find((taskDate: TaskDateModel) =>
          isSameDay(taskDate.date, date)
        );
        if (!isNullOrUndefined(targetTaskDate)) {
          if (targetTaskDate.status !== AcceptStatus.Declined && newStatus === AcceptStatus.Declined) {
            return 1;
          }
          return -1;
        }

        if (newStatus === AcceptStatus.Declined) {
          return 1;
        }
      })
      .reduce((count: number, value: number) => count + value, 0);
  }
}
