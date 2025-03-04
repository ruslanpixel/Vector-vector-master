import { Injectable } from '@angular/core';
import { VOID } from '@app/constants';
import {
  PermissionName,
  PermissionType,
  PlanningDate,
  PlanningServiceTaskDateModel,
  PlanningServiceTaskModel,
  PlanningServiceTasksModel,
  PlanningServiceTasksUserModel,
  ServiceTaskTimeModel
} from '@app/declarations';
import { getPermissionString, mapToVoid, tapError } from '@app/functions';
import { PlanningModifiedTimeService } from '@app/sections/planning-page/services/planning-modified-time.service';
import { AlertService, PlanningRequestsService, ServiceTasksRequestsService } from '@app/services';
import { Action, State, StateContext, Store } from '@ngxs/store';
import { isSameDay } from 'date-fns';
import { of } from 'rxjs';
import { Observable } from 'rxjs/internal/Observable';
import { switchMap, tap } from 'rxjs/operators';

import { CurrentUserState } from '../current-user/current-user.state';
import { PlanningTimeFundActions } from '../planning-time-fund/planning-time-fund.actions';
import { PlanningServiceTasksActions } from './planning-service-tasks.actions';

@State<PlanningServiceTasksModel>({
  name: 'PlanningServiceTasks',
  defaults: null
})
@Injectable()
export class PlanningServiceTasksState {
  constructor(
    private readonly store: Store,
    private readonly planningRequestsService: PlanningRequestsService,
    private readonly planningModifiedTimeService: PlanningModifiedTimeService,
    private readonly serviceTasksRequestsService: ServiceTasksRequestsService,
    private readonly alertService: AlertService
  ) {}

  @Action(PlanningServiceTasksActions.GetByDuration)
  public getByDuration(
    context: StateContext<PlanningServiceTasksModel>,
    actionPayload: PlanningServiceTasksActions.GetByDuration
  ): Observable<void> {
    const getServiceTasks$: Observable<void> = this.planningRequestsService
      .getServiceTasks(actionPayload.duration.start, actionPayload.duration.end)
      .pipe(
        tap((serviceTasks: PlanningServiceTasksModel) => {
          this.planningModifiedTimeService.lastTimeRowsState = null;
          this.planningModifiedTimeService.modifiedTaskId = null;
          context.setState(serviceTasks);
        }),
        mapToVoid()
      );

    const hasTimeFundReadOnlyMyTeamsPermission$: Observable<boolean> = this.store.selectOnce(
      CurrentUserState.hasTargetPermission(getPermissionString(PermissionName.TimeFund, PermissionType.ReadOnlyMyTeams))
    );

    return hasTimeFundReadOnlyMyTeamsPermission$.pipe(
      switchMap((hasTimeFundReadOnlyMyTeamsPermission: boolean) =>
        hasTimeFundReadOnlyMyTeamsPermission ? getServiceTasks$ : of(VOID)
      )
    );
  }

  @Action(PlanningServiceTasksActions.SetPlannedMinutes)
  public setPlannedMinutes(
    context: StateContext<PlanningServiceTasksModel>,
    actionPayload: PlanningServiceTasksActions.SetPlannedMinutes
  ): Observable<void> {
    const serviceTasks: PlanningServiceTasksModel = context.getState();
    const updatedUsers: PlanningServiceTasksUserModel[] = serviceTasks.users.map(
      (user: PlanningServiceTasksUserModel) => {
        if (user.userId !== actionPayload.plannedParams.userId) {
          return user;
        }
        const userServiceTasks: PlanningServiceTaskModel[] = user.serviceTasks.map(
          (serviceTask: PlanningServiceTaskModel) => {
            if (serviceTask.serviceTaskId !== actionPayload.plannedParams.serviceTaskId) {
              return serviceTask;
            }
            const dates: PlanningServiceTaskDateModel[] = serviceTask.dates.filter(
              (date: PlanningServiceTaskDateModel) =>
                actionPayload.plannedParams.dates.every((paramsDate: Date) => !isSameDay(paramsDate, date.date))
            );
            const modifiedDates: PlanningServiceTaskDateModel[] = actionPayload.plannedParams.dates.map(
              (paramsDate: Date) => ({
                date: paramsDate,
                plannedMinutes: actionPayload.plannedParams.minutes
              })
            );
            return {
              ...serviceTask,
              dates: [...dates, ...modifiedDates]
            };
          }
        );
        return {
          ...user,
          serviceTasks: userServiceTasks
        };
      }
    );

    context.setState({ users: updatedUsers });
    return this.serviceTasksRequestsService.postTime(actionPayload.plannedParams).pipe(
      tapError(() => {
        this.alertService.error('Не удалось изменить время на общей задаче');
        context.setState(serviceTasks);
      })
    );
  }

  @Action(PlanningServiceTasksActions.AddServiceTask)
  public addServiceTask(
    context: StateContext<PlanningServiceTasksModel>,
    actionPayload: PlanningServiceTasksActions.AddServiceTask
  ): Observable<void> {
    const serviceTasks: PlanningServiceTasksModel = context.getState();

    const newServiceTask: PlanningServiceTaskModel = {
      serviceTaskId: actionPayload.serviceTaskId,
      dates: []
    };

    const isUserExists: boolean = serviceTasks.users.some(
      (user: PlanningServiceTasksUserModel) => user.userId === actionPayload.userId
    );

    if (!isUserExists) {
      const newUser: PlanningServiceTasksUserModel = {
        userId: actionPayload.userId,
        serviceTasks: [newServiceTask]
      };
      context.setState({ users: [...serviceTasks.users, newUser] });
      return of(VOID);
    }

    const updatedUsers: PlanningServiceTasksUserModel[] = serviceTasks.users.map(
      (user: PlanningServiceTasksUserModel) => {
        if (user.userId !== actionPayload.userId) {
          return user;
        }
        return {
          ...user,
          serviceTasks: [...user.serviceTasks, newServiceTask]
        };
      }
    );

    context.setState({ users: updatedUsers });
    return of(VOID);
  }

  @Action(PlanningServiceTasksActions.RemoveServiceTask)
  public removeServiceTask(
    context: StateContext<PlanningServiceTasksModel>,
    actionPayload: PlanningServiceTasksActions.RemoveServiceTask
  ): Observable<void> {
    const serviceTasks: PlanningServiceTasksModel = context.getState();

    let targetServiceTask: PlanningServiceTaskModel;
    const updatedUsers: PlanningServiceTasksUserModel[] = serviceTasks.users.map(
      (user: PlanningServiceTasksUserModel) => {
        if (user.userId !== actionPayload.userId) {
          return user;
        }
        const userServiceTasks: PlanningServiceTaskModel[] = user.serviceTasks.filter(
          (serviceTask: PlanningServiceTaskModel) => {
            const isTarget: boolean = serviceTask.serviceTaskId === actionPayload.serviceTaskId;
            if (isTarget) {
              targetServiceTask = serviceTask;
            }
            return !isTarget;
          }
        );
        return {
          ...user,
          serviceTasks: userServiceTasks
        };
      }
    );

    const datesForRemovingFromTimeFund: PlanningDate[] = targetServiceTask.dates;
    context.dispatch(
      new PlanningTimeFundActions.RemovePlanningDataItemDates(actionPayload.userId, datesForRemovingFromTimeFund)
    );
    context.setState({ users: updatedUsers });

    const dateForServerRemoving: ServiceTaskTimeModel = {
      userId: actionPayload.userId,
      serviceTaskId: actionPayload.serviceTaskId,
      minutes: 0,
      dates: actionPayload.dates,
      deltaMinutes: []
    };

    return this.serviceTasksRequestsService.postTime(dateForServerRemoving).pipe(
      tapError(() => {
        const datesForAddingToTimeFund: PlanningDate[] = datesForRemovingFromTimeFund.map((date: PlanningDate) => ({
          ...date,
          plannedMinutes: -date.plannedMinutes
        }));
        context.dispatch(
          new PlanningTimeFundActions.RemovePlanningDataItemDates(actionPayload.userId, datesForAddingToTimeFund)
        );
        context.setState(serviceTasks);
      })
    );
  }

  @Action(PlanningServiceTasksActions.Clear)
  public clear(context: StateContext<PlanningServiceTasksModel>): Observable<void> {
    context.setState(null);
    return of(VOID);
  }
}
