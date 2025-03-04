import { Injectable } from '@angular/core';
import { VOID } from '@app/constants';
import { PlanningFilterModel, TaskStatus, UserSettingKey } from '@app/declarations';
import { PlanningFilterDto } from '@app/declarations/classes/dto';
import { convertDateForBackend, dateClearTime, isNullOrUndefined, isTaskStatus } from '@app/functions';
import { isDuration } from '@app/functions/type-guards/is-duration.type-guard';
import { SelectedTimePeriodService } from '@app/services';
import { Action, State, StateContext, Store } from '@ngxs/store';
import { Observable, of } from 'rxjs';
import { switchMap } from 'rxjs/operators';

import { PlanningAvailableFilterValuesActions } from '../planning-available-filter/planning-available-filter-values-actions';
import { PlanningDataActions } from '../planning-data/planning-data.actions';
import { PlanningLegendActions } from '../planning-legend/planning-legend.actions';
import { PlanningServiceTasksActions } from '../planning-service-tasks/planning-service-tasks.actions';
import { PlanningTimeFundActions } from '../planning-time-fund/planning-time-fund.actions';
import { UserSettingsActions, UserSettingsState } from '../user-settings';
import { PlanningFilterActions } from './planning-filter.actions';

@State<PlanningFilterModel>({
  name: 'PlanningFilter',
  defaults: null
})
@Injectable()
export class PlanningFilterState {
  constructor(private readonly selectedTimePeriodService: SelectedTimePeriodService, private readonly store: Store) {}

  @Action(PlanningFilterActions.Update)
  public update(
    context: StateContext<PlanningFilterModel>,
    actionPayload: PlanningFilterActions.Update
  ): Observable<void> {
    const state: PlanningFilterModel = new PlanningFilterDto({ ...context.getState() });
    if (state[actionPayload.key] === actionPayload.value) {
      return of(VOID);
    }
    if (actionPayload.key === 'duration' && isDuration(actionPayload.value)) {
      state[actionPayload.key] = actionPayload.value;
      this.selectedTimePeriodService.setTimePeriod(actionPayload.value);
      context.dispatch(new PlanningServiceTasksActions.GetByDuration(actionPayload.value));
      context.dispatch(new PlanningTimeFundActions.GetByDuration(actionPayload.value));
    }

    if (actionPayload.key === 'taskStatuses' && PlanningFilterState.isTaskStatusArray(actionPayload.value)) {
      state[actionPayload.key] = actionPayload.value;
    }

    if (actionPayload.key === 'onlyWithDatesInNewStatusCount' && typeof actionPayload.value === 'boolean') {
      state[actionPayload.key] = actionPayload.value;
    }

    if (
      actionPayload.key !== 'taskStatuses' &&
      actionPayload.key !== 'duration' &&
      actionPayload.key !== 'onlyWithDatesInNewStatusCount' &&
      PlanningFilterState.isStringArray(actionPayload.value)
    ) {
      state[actionPayload.key] = actionPayload.value;
    }

    context.dispatch(new PlanningDataActions.Get(state));
    context.dispatch(
      new UserSettingsActions.SaveSetting({
        key: UserSettingKey.PlanningFiltersValue,
        data: {
          ...state,
          duration: {
            start: convertDateForBackend(state.duration.start),
            end: convertDateForBackend(state.duration.end)
          }
        }
      })
    );

    context.setState(state);
    return of(VOID);
  }

  @Action(PlanningFilterActions.Set)
  public set(context: StateContext<PlanningFilterModel>): Observable<void> {
    return this.store
      .selectOnce(UserSettingsState.getByKey<PlanningFilterModel>(UserSettingKey.PlanningFiltersValue))
      .pipe(
        switchMap((planningFilter: PlanningFilterModel) => {
          const data: PlanningFilterModel = new PlanningFilterDto(planningFilter);
          const dataWithParsedDate: PlanningFilterModel = {
            ...data,
            duration: {
              start: dateClearTime(data.duration.start),
              end: dateClearTime(data.duration.end)
            }
          };

          context.setState(dataWithParsedDate);
          this.selectedTimePeriodService.setTimePeriod(dataWithParsedDate.duration);

          context.dispatch(new PlanningDataActions.Get(dataWithParsedDate));
          context.dispatch(new PlanningServiceTasksActions.GetByDuration(dataWithParsedDate.duration));
          context.dispatch(new PlanningTimeFundActions.GetByDuration(dataWithParsedDate.duration));
          return of(VOID);
        })
      );
  }

  @Action(PlanningFilterActions.Reset)
  public reset(context: StateContext<PlanningFilterModel>): Observable<void> {
    const currentState: PlanningFilterModel = context.getState();

    const emptyState: PlanningFilterModel = new PlanningFilterDto({
      duration: currentState.duration
    });
    context.setState(emptyState);

    this.selectedTimePeriodService.setTimePeriod(emptyState.duration);

    context.dispatch(
      new UserSettingsActions.SaveSetting({ key: UserSettingKey.PlanningFiltersValue, data: emptyState })
    );
    context.dispatch(new PlanningDataActions.Get(emptyState));
    context.dispatch(new PlanningServiceTasksActions.GetByDuration(emptyState.duration));
    context.dispatch(new PlanningTimeFundActions.GetByDuration(emptyState.duration));
    return of(VOID);
  }

  @Action(PlanningFilterActions.Clear)
  public clear(context: StateContext<PlanningFilterModel>): Observable<void> {
    context.setState(null);
    context.dispatch(new PlanningLegendActions.Clear());
    context.dispatch(new PlanningDataActions.Clear());
    context.dispatch(new PlanningTimeFundActions.Clear());
    context.dispatch(new PlanningServiceTasksActions.Clear());
    context.dispatch(new PlanningAvailableFilterValuesActions.Clear());
    return of(VOID);
  }

  private static isTaskStatusArray(array: unknown): array is TaskStatus[] {
    return isNullOrUndefined(array) || (Array.isArray(array) && (array.length === 0 || isTaskStatus(array[0])));
  }

  private static isStringArray(array: unknown): array is string[] {
    return isNullOrUndefined(array) || (Array.isArray(array) && (array.length === 0 || typeof array[0] === 'string'));
  }
}
