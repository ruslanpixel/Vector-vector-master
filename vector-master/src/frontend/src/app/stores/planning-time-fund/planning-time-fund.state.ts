import { Injectable } from '@angular/core';
import { VOID } from '@app/constants';
import {
  PermissionName,
  PermissionType,
  PlannedDeltaTime,
  PlannedServiceTask,
  PlanningDataItemDateModel,
  PlanningDate,
  PlanningServiceTaskDateModel,
  PlanningServiceTaskModel,
  PlanningServiceTasksModel,
  PlanningServiceTasksUserModel,
  PlanningTimeFundDateModel,
  PlanningTimeFundDateWithServiceTasks,
  PlanningTimeFundModel,
  PlanningTimeFundTeamModel,
  PlanningTimeFundUserModel,
  PlanningTimeFundUserWithServiceTasks,
  PlanningTimeFundWithServiceTasks
} from '@app/declarations';
import { getPermissionString, isNullOrUndefined, mapToVoid, tapError } from '@app/functions';
import { PlanningModifiedTimeService } from '@app/sections/planning-page/services/planning-modified-time.service';
import { PlanningRequestsService } from '@app/services';
import { Action, createSelector, State, StateContext, Store } from '@ngxs/store';
import { isSameDay } from 'date-fns';
import { Observable, of } from 'rxjs';
import { switchMap, tap } from 'rxjs/operators';

import { CurrentUserState } from '../current-user/current-user.state';
import { PlanningDataActions } from '../planning-data';
import { PlanningServiceTasksActions, PlanningServiceTasksState } from '../planning-service-tasks';
import { PlanningTimeFundActions } from './planning-time-fund.actions';

@State<PlanningTimeFundModel>({
  name: 'PlanningTimeFund',
  defaults: null
})
@Injectable()
export class PlanningTimeFundState {
  constructor(
    private readonly store: Store,
    private readonly planningRequestsService: PlanningRequestsService,
    private readonly planningModifiedTimeService: PlanningModifiedTimeService
  ) {}

  @Action(PlanningTimeFundActions.GetByDuration)
  public getByDuration(
    context: StateContext<PlanningTimeFundModel>,
    actionPayload: PlanningTimeFundActions.GetByDuration
  ): Observable<void> {
    const getPlanningTimeFund$: Observable<void> = this.planningRequestsService
      .getTimeFund(actionPayload.duration.start, actionPayload.duration.end)
      .pipe(
        tap((timeFund: PlanningTimeFundModel) => {
          this.planningModifiedTimeService.lastTimeRowsState = null;
          this.planningModifiedTimeService.modifiedTaskId = null;
          context.setState(timeFund);
        }),
        mapToVoid()
      );

    const hasTimeFundReadOnlyMyTeamsPermission$: Observable<boolean> = this.store.selectOnce(
      CurrentUserState.hasTargetPermission(getPermissionString(PermissionName.TimeFund, PermissionType.ReadOnlyMyTeams))
    );

    return hasTimeFundReadOnlyMyTeamsPermission$.pipe(
      switchMap((hasTimeFundReadOnlyMyTeamsPermission: boolean) =>
        hasTimeFundReadOnlyMyTeamsPermission ? getPlanningTimeFund$ : of(VOID)
      )
    );
  }

  @Action(PlanningTimeFundActions.SetPlannedMinutes)
  public setPlannedMinutes(
    context: StateContext<PlanningTimeFundModel>,
    actionPayload: PlanningTimeFundActions.SetPlannedMinutes
  ): Observable<void> {
    const timeFund: PlanningTimeFundModel = context.getState();
    if (!isNullOrUndefined(timeFund)) {
      const updatedTeams: PlanningTimeFundTeamModel[] = PlanningTimeFundState.changeAvailableWorkingMinutesByDeltaTime(
        timeFund.teams,
        actionPayload.plannedParams.userId,
        actionPayload.plannedParams.deltaMinutes
      );
      context.setState({
        teams: updatedTeams
      });
    }

    return context.dispatch(new PlanningDataActions.SetPlannedMinutes(actionPayload.plannedParams)).pipe(
      tapError(() => {
        context.setState(timeFund);
      })
    );
  }

  @Action(PlanningTimeFundActions.SetServiceTaskPlannedMinutes)
  public setServiceTaskPlannedMinutes(
    context: StateContext<PlanningTimeFundModel>,
    actionPayload: PlanningTimeFundActions.SetServiceTaskPlannedMinutes
  ): Observable<void> {
    const timeFund: PlanningTimeFundModel = context.getState();
    if (!isNullOrUndefined(timeFund)) {
      const updatedTeams: PlanningTimeFundTeamModel[] = PlanningTimeFundState.changeAvailableWorkingMinutesByDeltaTime(
        timeFund.teams,
        actionPayload.plannedParams.userId,
        actionPayload.plannedParams.deltaMinutes
      );
      context.setState({
        teams: updatedTeams
      });
    }

    return context.dispatch(new PlanningServiceTasksActions.SetPlannedMinutes(actionPayload.plannedParams)).pipe(
      tapError(() => {
        context.setState(timeFund);
      })
    );
  }

  @Action(PlanningTimeFundActions.RemovePlanningDataItemDates)
  public removePlanningDataItemDates(
    context: StateContext<PlanningTimeFundModel>,
    actionPayload: PlanningTimeFundActions.RemovePlanningDataItemDates
  ): Observable<void> {
    const timeFund: PlanningTimeFundModel = context.getState();
    const updatedTimeFund: PlanningTimeFundModel = {
      teams: timeFund.teams.map((team: PlanningTimeFundTeamModel) => {
        const users: PlanningTimeFundUserModel[] = team.users.map((user: PlanningTimeFundUserModel) => {
          if (user.userId !== actionPayload.userId) {
            return user;
          }
          const dates: PlanningTimeFundDateModel[] = user.dates.map((date: PlanningTimeFundDateModel) => {
            const targetDate: PlanningDate = actionPayload.dates.find((dataDate: PlanningDataItemDateModel) =>
              isSameDay(dataDate.date, date.date)
            );
            if (isNullOrUndefined(targetDate)) {
              return date;
            }
            return {
              ...date,
              availableWorkingMinutes: date.availableWorkingMinutes + targetDate.plannedMinutes
            };
          });
          return {
            ...user,
            dates
          };
        });
        return {
          ...team,
          users
        };
      })
    };
    context.setState(updatedTimeFund);
    return of(VOID);
  }

  @Action(PlanningTimeFundActions.Clear)
  public clear(context: StateContext<PlanningTimeFundModel>): Observable<void> {
    context.setState(null);
    return of(VOID);
  }

  public static timeFundWithServiceTasks(): (
    timeFund: PlanningTimeFundModel,
    serviceTasks: PlanningServiceTasksModel
  ) => PlanningTimeFundWithServiceTasks {
    return createSelector(
      [PlanningTimeFundState, PlanningServiceTasksState],
      (timeFund: PlanningTimeFundModel, serviceTasks: PlanningServiceTasksModel) => {
        return {
          teams: timeFund.teams.map((team: PlanningTimeFundTeamModel) => {
            const users: PlanningTimeFundUserWithServiceTasks[] = PlanningTimeFundState.convertToUsersWithServiceTasks(
              team.users,
              serviceTasks
            );
            return {
              ...team,
              users
            };
          })
        };
      }
    );
  }

  public static timeFundWithoutTeams(): (
    timeFund: PlanningTimeFundWithServiceTasks
  ) => PlanningTimeFundUserWithServiceTasks[] {
    return createSelector(
      [PlanningTimeFundState.timeFundWithServiceTasks()],
      (timeFund: PlanningTimeFundWithServiceTasks) => {
        const processedUserIds: string[] = [];
        const usersTimeFund: PlanningTimeFundUserWithServiceTasks[] = [];
        for (const teamTimeFund of timeFund.teams) {
          for (const userTimeFund of teamTimeFund.users) {
            if (processedUserIds.includes(userTimeFund.userId)) {
              continue;
            }
            processedUserIds.push(userTimeFund.userId);
            usersTimeFund.push(userTimeFund);
          }
        }
        return usersTimeFund;
      }
    );
  }

  private static convertToUsersWithServiceTasks(
    users: PlanningTimeFundUserModel[],
    serviceTasks: PlanningServiceTasksModel
  ): PlanningTimeFundUserWithServiceTasks[] {
    return users.map((user: PlanningTimeFundUserModel) => {
      const userServiceTasks: PlanningServiceTaskModel[] = serviceTasks.users.find(
        (serviceTasksUser: PlanningServiceTasksUserModel) => serviceTasksUser.userId === user.userId
      )?.serviceTasks;

      const userConvertedServiceTasks: PlanningServiceTaskModel[] = isNullOrUndefined(userServiceTasks)
        ? []
        : PlanningTimeFundState.convertToUserServiceTasks(userServiceTasks, user);

      const dates: PlanningTimeFundDateWithServiceTasks[] = PlanningTimeFundState.convertToDatesWithServiceTasks(
        user.dates,
        userConvertedServiceTasks
      );
      return {
        ...user,
        dates,
        serviceTasks: userConvertedServiceTasks
      };
    });
  }

  private static convertToUserServiceTasks(
    serviceTasks: PlanningServiceTaskModel[],
    user: PlanningTimeFundUserModel
  ): PlanningServiceTaskModel[] {
    return serviceTasks.map((serviceTask: PlanningServiceTaskModel) => {
      const serviceTaskDates: PlanningServiceTaskDateModel[] = user.dates.map((date: PlanningTimeFundDateModel) => {
        const plannedMinutes: number = serviceTask.dates.find((serviceTaskDate: PlanningServiceTaskDateModel) =>
          isSameDay(serviceTaskDate.date, date.date)
        )?.plannedMinutes;
        return {
          date: date.date,
          plannedMinutes: isNullOrUndefined(plannedMinutes) ? 0 : plannedMinutes
        };
      });
      return {
        ...serviceTask,
        dates: serviceTaskDates
      };
    });
  }

  private static convertToDatesWithServiceTasks(
    dates: PlanningTimeFundDateModel[],
    userServiceTasks: PlanningServiceTaskModel[]
  ): PlanningTimeFundDateWithServiceTasks[] {
    return dates.map((date: PlanningTimeFundDateModel, index: number) => {
      const plannedServiceTasks: PlannedServiceTask[] = userServiceTasks.reduce(
        (planned: PlannedServiceTask[], serviceTask: PlanningServiceTaskModel) => {
          if (serviceTask.dates[index].plannedMinutes > 0) {
            planned.push({
              id: serviceTask.serviceTaskId,
              plannedMinutes: serviceTask.dates[index].plannedMinutes
            });
          }
          return planned;
        },
        []
      );
      return {
        ...date,
        plannedServiceTasks
      };
    });
  }

  private static changeAvailableWorkingMinutesByDeltaTime(
    teams: PlanningTimeFundTeamModel[],
    userId: string,
    deltaMinutes: PlannedDeltaTime[]
  ): PlanningTimeFundTeamModel[] {
    return teams.map((team: PlanningTimeFundTeamModel) => {
      const users: PlanningTimeFundUserModel[] = team.users.map((user: PlanningTimeFundUserModel) => {
        if (user.userId !== userId) {
          return user;
        }
        const dates: PlanningTimeFundDateModel[] = user.dates.map((date: PlanningTimeFundDateModel) => {
          const deltaTime: PlannedDeltaTime = deltaMinutes.find((delta: PlannedDeltaTime) =>
            isSameDay(delta.date, date.date)
          );
          if (isNullOrUndefined(deltaTime)) {
            return date;
          }
          return {
            ...date,
            availableWorkingMinutes: date.availableWorkingMinutes + deltaTime.minutes
          };
        });
        return {
          ...user,
          dates
        };
      });
      return {
        ...team,
        users
      };
    });
  }
}
