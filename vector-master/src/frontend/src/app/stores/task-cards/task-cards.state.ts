import { Injectable } from '@angular/core';
import { TASK_STATUSES, VOID } from '@app/constants';
import {
  ActualTimeMultipleModel,
  TaskCardModel,
  TaskCardsListModel,
  TaskCardsWithFilters,
  TaskStatus,
  TaskStatusInfo,
  TimesheetFilterModel,
  TimesheetValidFilterValuesModel,
  UserSettingKey
} from '@app/declarations';
import { FlippedCardData } from '@app/declarations/interfaces/flipped-card-data.interface';
import { isNullOrUndefined, mapToVoid, tapError } from '@app/functions';
import { TimesheetCardFlippingService } from '@app/sections/timesheet-page/services/timesheet-card-flipping.service';
import {
  AlertService,
  LaborAccountingRequestsService,
  LayoutErrorsService,
  UserTasksRequestsService
} from '@app/services';
import { Action, createSelector, State, StateContext, Store } from '@ngxs/store';
import { Observable, of, throwError } from 'rxjs';
import { catchError, switchMap, take, tap } from 'rxjs/operators';

import { UserSettingsState } from '../user-settings/user-settings.state';
import { TaskCardsActions } from './task-cards.actions';

@State<TaskCardsWithFilters>({
  name: 'TaskCards',
  defaults: null
})
@Injectable()
export class TaskCardsState {
  constructor(
    private readonly layoutErrorsService: LayoutErrorsService,
    private readonly laborAccountingRequestsService: LaborAccountingRequestsService,
    private readonly userTasksRequestsService: UserTasksRequestsService,
    private readonly timesheetCardFlippingService: TimesheetCardFlippingService,
    private readonly alertService: AlertService,
    private readonly store: Store
  ) {}

  @Action(TaskCardsActions.Get)
  public get(context: StateContext<TaskCardsWithFilters>): Observable<void> {
    return this.store
      .selectOnce(UserSettingsState.getByKey<TimesheetFilterModel>(UserSettingKey.TimesheetFiltersValue))
      .pipe(
        switchMap((timesheetFilter: TimesheetFilterModel) => {
          return this.laborAccountingRequestsService.getTaskCards(timesheetFilter).pipe(
            catchError((error: unknown) => {
              this.layoutErrorsService.setForbiddenError();
              return throwError(error);
            }),
            tap((tasksList: TaskCardsListModel) => {
              const convertedMap: Map<TaskStatus, TaskCardModel[]> = new Map();
              const taskStatuses: TaskStatusInfo[] = Array.from(TASK_STATUSES.values());
              for (const taskStatus of taskStatuses) {
                convertedMap.set(taskStatus.status, tasksList.tasks[taskStatus.status]);
              }
              context.setState({
                tasks: convertedMap,
                availableFilterValues: tasksList.validFilterValues
              });
            }),
            mapToVoid()
          );
        })
      );
  }

  @Action(TaskCardsActions.ChangeCardStatus)
  public changeCardStatus(
    context: StateContext<TaskCardsWithFilters>,
    actionPayload: TaskCardsActions.ChangeCardStatus
  ): Observable<void> {
    const state: TaskCardsWithFilters = context.getState();
    const updatedTaskCards: Map<TaskStatus, TaskCardModel[]> = new Map(state.tasks);

    let targetTaskCard: TaskCardModel;
    const oldStatusCards: TaskCardModel[] = updatedTaskCards
      .get(actionPayload.oldStatus)
      .filter((taskCard: TaskCardModel) => {
        const isTarget: boolean = taskCard.userTaskId === actionPayload.userTaskId;
        if (isTarget) {
          targetTaskCard = {
            ...taskCard,
            status: actionPayload.newStatus
          };
        }
        return !isTarget;
      });
    const newStatusCards: TaskCardModel[] = [...updatedTaskCards.get(actionPayload.newStatus), targetTaskCard];

    updatedTaskCards.set(actionPayload.oldStatus, oldStatusCards);
    updatedTaskCards.set(actionPayload.newStatus, newStatusCards);
    context.patchState({ tasks: updatedTaskCards });

    return this.userTasksRequestsService
      .postStatus({
        taskId: targetTaskCard.id,
        userTaskId: targetTaskCard.userTaskId,
        status: actionPayload.newStatus,
        oldStatus: actionPayload.oldStatus,
        message: actionPayload.message
      })
      .pipe(
        tapError(() => {
          this.alertService.error('Не удалось изменить статус');
          context.setState(state);
        }),
        mapToVoid()
      );
  }

  @Action(TaskCardsActions.UpdateTotalActualTime)
  public updateTotalActualTime(
    context: StateContext<TaskCardsWithFilters>,
    actionPayload: TaskCardsActions.UpdateTotalActualTime
  ): Observable<void> {
    const state: TaskCardsWithFilters = context.getState();

    if (isNullOrUndefined(state)) {
      return of(VOID);
    }

    const updatedTaskCards: Map<TaskStatus, TaskCardModel[]> = new Map(state.tasks);

    const statuses: TaskStatus[] = Array.from(updatedTaskCards.keys());

    for (const status of statuses) {
      const currentStatusCards: TaskCardModel[] = updatedTaskCards.get(status);
      const updatedCurrentStatusCards: TaskCardModel[] = currentStatusCards.map((taskCard: TaskCardModel) => {
        if (taskCard.userTaskId !== actionPayload.userTaskId) {
          return taskCard;
        }
        return {
          ...taskCard,
          totalActualMinutes: taskCard.totalActualMinutes + actionPayload.deltaMinutes
        };
      });
      updatedTaskCards.set(status, updatedCurrentStatusCards);
    }

    context.patchState({ tasks: updatedTaskCards });
    return of(VOID);
  }

  @Action(TaskCardsActions.UpdateTotalActualTimeWithRequest)
  public updateTotalActualTimeWithRequest(
    context: StateContext<TaskCardsWithFilters>,
    actionPayload: TaskCardsActions.UpdateTotalActualTimeWithRequest
  ): Observable<void> {
    const cardData: ActualTimeMultipleModel = actionPayload.actualTimeForBackend;
    const state: TaskCardsWithFilters = context.getState();

    context.dispatch(new TaskCardsActions.UpdateTotalActualTime(cardData.userTaskId, actionPayload.deltaMinutes));

    return this.timesheetCardFlippingService.flippedCardData$.pipe(
      take(1),
      switchMap((flippedCardData: Map<string, FlippedCardData>) => {
        const flippedCardDataByTaskId: FlippedCardData = flippedCardData.get(cardData.userTaskId);
        const modifiedFlippedCardData: Map<string, FlippedCardData> = new Map(flippedCardData);
        modifiedFlippedCardData.set(cardData.userTaskId, {
          ...flippedCardDataByTaskId,
          actualMinutes: cardData.minutes
        });
        this.timesheetCardFlippingService.flippedCardData$.next(modifiedFlippedCardData);

        return this.userTasksRequestsService.postActualTimeMultiple(actionPayload.actualTimeForBackend).pipe(
          tapError(() => {
            this.alertService.error('Не удалось списать время');
            this.timesheetCardFlippingService.flippedCardData$.next(flippedCardData);
            context.setState(state);
          }),
          mapToVoid()
        );
      })
    );
  }

  @Action(TaskCardsActions.UpdateDatesInDeclinedStatusCount)
  public updateDatesInDeclinedStatusCount(
    context: StateContext<TaskCardsWithFilters>,
    actionPayload: TaskCardsActions.UpdateDatesInDeclinedStatusCount
  ): Observable<void> {
    const state: TaskCardsWithFilters = context.getState();

    if (isNullOrUndefined(state)) {
      return of(VOID);
    }

    const updatedTaskCards: Map<TaskStatus, TaskCardModel[]> = new Map(state.tasks);
    const statuses: TaskStatus[] = Array.from(updatedTaskCards.keys());

    for (const status of statuses) {
      const currentStatusCards: TaskCardModel[] = updatedTaskCards.get(status);
      const updatedCurrentStatusCards: TaskCardModel[] = currentStatusCards.map((taskCard: TaskCardModel) => {
        if (taskCard.userTaskId !== actionPayload.userTaskId) {
          return taskCard;
        }
        return {
          ...taskCard,
          datesInDeclinedStatusCount: taskCard.datesInDeclinedStatusCount + actionPayload.count
        };
      });
      updatedTaskCards.set(status, updatedCurrentStatusCards);
    }

    context.patchState({ tasks: updatedTaskCards });
    return of(VOID);
  }

  @Action(TaskCardsActions.Clear)
  public clear(context: StateContext<TaskCardsWithFilters>): Observable<void> {
    context.setState(null);
    return of(VOID);
  }

  public static getTaskCards(): (state: TaskCardsWithFilters) => Map<TaskStatus, TaskCardModel[]> {
    return createSelector([TaskCardsState], (state: TaskCardsWithFilters) => state.tasks);
  }

  public static getAvailableFilters(): (state: TaskCardsWithFilters) => TimesheetValidFilterValuesModel {
    return createSelector([TaskCardsState], (state: TaskCardsWithFilters) => state.availableFilterValues);
  }
}
