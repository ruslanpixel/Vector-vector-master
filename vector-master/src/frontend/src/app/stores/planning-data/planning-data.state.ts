import { Injectable } from '@angular/core';
import { VOID } from '@app/constants';
import {
  AcceptStatus,
  ChangeMultipleDayStatusModel,
  PlanningDataItemDateModel,
  PlanningDataItemModel,
  PlanningDataModel,
  PlanningModel
} from '@app/declarations';
import { isNullOrUndefined, mapToVoid, tapError } from '@app/functions';
import { PlanningModifiedTimeService } from '@app/sections/planning-page/services/planning-modified-time.service';
import { AlertService, LayoutErrorsService, PlanningRequestsService, UserTasksRequestsService } from '@app/services';
import { Action, State, StateContext } from '@ngxs/store';
import { isAfter, isSameDay } from 'date-fns';
import { forkJoin, Observable, of, throwError } from 'rxjs';
import { catchError, tap } from 'rxjs/operators';

import { PlanningAvailableFilterValuesActions } from '../planning-available-filter';
import { PlanningLegendActions } from '../planning-legend';
import { PlanningTimeFundActions } from '../planning-time-fund/planning-time-fund.actions';
import { PlanningDataActions } from './planning-data.actions';

@State<PlanningDataModel>({
  name: 'PlanningData',
  defaults: null
})
@Injectable()
export class PlanningDataState {
  constructor(
    private readonly layoutErrorsService: LayoutErrorsService,
    private readonly planningRequestsService: PlanningRequestsService,
    private readonly userTasksRequestsService: UserTasksRequestsService,
    private readonly alertService: AlertService,
    private readonly planningModifiedTimeService: PlanningModifiedTimeService
  ) {}

  @Action(PlanningDataActions.Get)
  public getByDuration(
    context: StateContext<PlanningDataModel>,
    actionPayload: PlanningDataActions.Get
  ): Observable<void> {
    return this.planningRequestsService.getPlanning(actionPayload.filterData).pipe(
      catchError((error: unknown) => {
        this.layoutErrorsService.setForbiddenError();
        return throwError(error);
      }),
      tap((planning: PlanningModel) => {
        this.planningModifiedTimeService.lastTimeRowsState = null;
        this.planningModifiedTimeService.modifiedTaskId = null;
        context.setState(planning.data);
        context.dispatch(new PlanningAvailableFilterValuesActions.Set(planning.validFilterValues));
        context.dispatch(new PlanningLegendActions.Set(planning.legend));
      }),
      mapToVoid()
    );
  }

  @Action(PlanningDataActions.SetPlannedMinutes)
  public setPlannedMinutes(
    context: StateContext<PlanningDataModel>,
    actionPayload: PlanningDataActions.SetPlannedMinutes
  ): Observable<void> {
    const data: PlanningDataModel = context.getState();

    if (isNullOrUndefined(data)) {
      return of(VOID);
    }

    const updatedData: PlanningDataModel = PlanningDataState.setDaysData(
      data,
      actionPayload.plannedParams.userTaskId,
      actionPayload.plannedParams.days,
      (dateData: PlanningDataItemDateModel) => ({
        ...dateData,
        plannedMinutes: actionPayload.plannedParams.minutes
      })
    );

    this.planningModifiedTimeService.modifiedTaskId = actionPayload.plannedParams.taskId;
    context.setState(updatedData);
    return this.userTasksRequestsService.postPlannedTimeMultiple(actionPayload.plannedParams).pipe(
      tapError(() => {
        this.alertService.error('Не удалось запланировать время');
        this.planningModifiedTimeService.modifiedTaskId = actionPayload.plannedParams.taskId;
        context.setState(data);
      })
    );
  }

  @Action(PlanningDataActions.SetActualMinutes)
  public setActualMinutes(
    context: StateContext<PlanningDataModel>,
    actionPayload: PlanningDataActions.SetActualMinutes
  ): Observable<void> {
    const data: PlanningDataModel = context.getState();
    if (isNullOrUndefined(data)) {
      return of(VOID);
    }

    const updatedData: PlanningDataModel = PlanningDataState.setDaysData(
      data,
      actionPayload.userTaskId,
      actionPayload.dates,
      (dateData: PlanningDataItemDateModel) => ({
        ...dateData,
        actualMinutes: dateData.actualMinutes + actionPayload.deltaMinutes,
        status: AcceptStatus.Fixed
      })
    );

    this.planningModifiedTimeService.modifiedTaskId = actionPayload.taskId;
    context.setState(updatedData);
    return of(VOID);
  }

  @Action(PlanningDataActions.SetDaysStatus)
  public setDaysStatus(
    context: StateContext<PlanningDataModel>,
    actionPayload: PlanningDataActions.SetDaysStatus
  ): Observable<void> {
    const data: PlanningDataModel = context.getState();

    if (isNullOrUndefined(data)) {
      return of(VOID);
    }

    const updatedData: PlanningDataModel = PlanningDataState.setDaysData(
      data,
      actionPayload.data.userTaskId,
      actionPayload.data.days,
      (dateData: PlanningDataItemDateModel) => ({
        ...dateData,
        status: actionPayload.data.status
      })
    );

    this.planningModifiedTimeService.modifiedTaskId = actionPayload.data.taskId;
    context.setState(updatedData);

    if (!actionPayload.withRequest) {
      return of(VOID);
    }

    return this.userTasksRequestsService.postMultipleStatus(actionPayload.data).pipe(
      tapError(() => {
        context.setState(data);
      })
    );
  }

  @Action(PlanningDataActions.SetCommentsCount)
  public setCommentsCount(
    context: StateContext<PlanningDataModel>,
    actionPayload: PlanningDataActions.SetCommentsCount
  ): Observable<void> {
    const data: PlanningDataModel = context.getState();

    if (isNullOrUndefined(data)) {
      return of(VOID);
    }

    const updatedData: PlanningDataModel = PlanningDataState.setDaysData(
      data,
      actionPayload.userTaskId,
      [actionPayload.date],
      (dateData: PlanningDataItemDateModel) => ({
        ...dateData,
        commentsCount: actionPayload.commentsCount
      })
    );

    this.planningModifiedTimeService.modifiedTaskId = actionPayload.taskId;
    context.setState(updatedData);
    return of(VOID);
  }

  @Action(PlanningDataActions.ClearUserTaskTime)
  public clearUserTaskTimeFromToday(
    context: StateContext<PlanningDataModel>,
    actionPayload: PlanningDataActions.ClearUserTaskTime
  ): Observable<void> {
    const planningData: PlanningDataModel = context.getState();

    if (isNullOrUndefined(planningData)) {
      return of(VOID);
    }

    const planningItem: PlanningDataItemModel = planningData.items.find(
      (item: PlanningDataItemModel) => item.userTaskId === actionPayload.userTaskId
    );
    if (isNullOrUndefined(planningItem)) {
      return of(VOID);
    }
    const clearedDates: PlanningDataItemDateModel[] = planningItem.dates.reduce(
      (dates: PlanningDataItemDateModel[], date: PlanningDataItemDateModel) => {
        if (isNullOrUndefined(date.date) || isAfter(date.date, actionPayload.date)) {
          dates.push(date);
        }
        return dates;
      },
      []
    );
    return context.dispatch(
      new PlanningTimeFundActions.RemovePlanningDataItemDates(actionPayload.userId, clearedDates)
    );
  }

  @Action(PlanningDataActions.UndoDayStatusChanges)
  public undoDayStatusChanges(
    context: StateContext<PlanningDataModel>,
    actionPayload: PlanningDataActions.UndoDayStatusChanges
  ): Observable<void> {
    const planningData: PlanningDataModel = context.getState();

    if (isNullOrUndefined(planningData)) {
      return of(VOID);
    }

    this.planningModifiedTimeService.modifiedTaskId = actionPayload.taskId;
    context.setState(actionPayload.snapshot);

    const requests$: Observable<
      void
    >[] = actionPayload.undoData.map((changeMultipleDayStatusData: ChangeMultipleDayStatusModel) =>
      this.userTasksRequestsService.postMultipleStatus(changeMultipleDayStatusData)
    );

    return forkJoin(requests$).pipe(
      tapError(() => {
        context.setState(planningData);
      }),
      mapToVoid()
    );
  }

  @Action(PlanningDataActions.Clear)
  public clear(context: StateContext<PlanningDataModel>): Observable<void> {
    context.setState(null);
    return of(VOID);
  }

  private static setDaysData(
    data: PlanningDataModel,
    userTaskId: string,
    dates: Date[],
    updateDataCallback: (data: PlanningDataItemDateModel) => PlanningDataItemDateModel
  ): PlanningDataModel {
    let dataItemFound: boolean = false;

    const updatedDataItems: PlanningDataItemModel[] = data.items.map((dataItem: PlanningDataItemModel) => {
      if (dataItemFound || dataItem.userTaskId !== userTaskId) {
        return dataItem;
      }
      dataItemFound = true;

      const dataItemDates: PlanningDataItemDateModel[] = [];
      const updatedDataItemDates: PlanningDataItemDateModel[] = [];

      for (const dataItemDate of dataItem.dates) {
        const isTargetDate: boolean = dates.some((date: Date) => isSameDay(date, dataItemDate.date));
        if (!isTargetDate) {
          dataItemDates.push(dataItemDate);
          continue;
        }
        updatedDataItemDates.push(updateDataCallback(dataItemDate));
      }

      const createdDataItemDates: PlanningDataItemDateModel[] = dates.reduce(
        (result: PlanningDataItemDateModel[], date: Date) => {
          const isNewDate: boolean = updatedDataItemDates.every(
            (dataItemDate: PlanningDataItemDateModel) => !isSameDay(dataItemDate.date, date)
          );
          if (!isNewDate) {
            return result;
          }
          result.push(
            updateDataCallback({
              date,
              plannedMinutes: 0,
              actualMinutes: 0,
              commentsCount: 0,
              status: AcceptStatus.New
            })
          );
          return result;
        },
        []
      );
      return {
        ...dataItem,
        dates: [...dataItemDates, ...updatedDataItemDates, ...createdDataItemDates]
      };
    });

    if (dataItemFound) {
      return { items: updatedDataItems };
    }

    const newDataItemDates: PlanningDataItemDateModel[] = dates.map((date: Date) =>
      updateDataCallback({
        date,
        plannedMinutes: 0,
        actualMinutes: 0,
        commentsCount: 0,
        status: AcceptStatus.New
      })
    );

    const newDataItem: PlanningDataItemModel = {
      userTaskId,
      dates: newDataItemDates
    };

    return { items: [...updatedDataItems, newDataItem] };
  }
}
