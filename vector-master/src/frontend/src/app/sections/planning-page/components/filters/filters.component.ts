import { ChangeDetectionStrategy, Component, ViewEncapsulation } from '@angular/core';
import { TASK_STATUSES } from '@app/constants';
import {
  MarkModel,
  PlanningFilterModel,
  PlanningFiltersVisibilityModel,
  PlanningValidFilterValuesModel,
  TaskStatus,
  TaskStatusInfo,
  UserSettingKey,
  UserSettingModel,
  UserShortModel,
  ValuePair,
  VisibilitySettingModel
} from '@app/declarations';
import {
  distinctUntilSerializedChanged,
  filterNotNil,
  getUserTextRepresentation,
  isNullOrUndefined,
  sortByProperty
} from '@app/functions';
import {
  MarksTreeState,
  PlanningAvailableFilterValuesState,
  PlanningFilterActions,
  PlanningFilterState,
  UserSettingsActions,
  UserSettingsState,
  UsersState
} from '@app/stores';
import { Store } from '@ngxs/store';
import { combineLatest, Observable, of } from 'rxjs';
import { filter, map, shareReplay, take } from 'rxjs/operators';

import { PlanningRowsService } from '../../services/planning-rows.service';

interface FilterSetting {
  name: string;
  filterField: keyof PlanningFilterModel;
  label: string;
  visibility: boolean;
  data$: Observable<ValuePair[]>;
  selectedValues$: Observable<string[]>;
}

@Component({
  selector: 'app-filters',
  templateUrl: './filters.component.html',
  styleUrls: ['./filters.component.scss'],
  encapsulation: ViewEncapsulation.Emulated,
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class FiltersComponent {
  public get isResetButtonVisible(): boolean {
    return (
      this.filtersSettings.some((filterSetting: FilterSetting) => filterSetting.visibility) ||
      this.projectsAndStagesSettings.visibility
    );
  }

  public readonly filter$: Observable<PlanningFilterModel> = this.store
    .select(PlanningFilterState)
    .pipe(filterNotNil(), distinctUntilSerializedChanged(), shareReplay(1));

  public readonly availableFilterValues$: Observable<PlanningValidFilterValuesModel> = this.store
    .select(PlanningAvailableFilterValuesState)
    .pipe(filterNotNil(), shareReplay(1));

  private readonly marks$: Observable<ValuePair[]> = combineLatest([
    this.availableFilterValues$,
    this.store.select(MarksTreeState.getMarks()).pipe(filterNotNil())
  ]).pipe(
    map(([availableFilterValues, marks]: [PlanningValidFilterValuesModel, MarkModel[]]) => {
      const markIds: string[] = availableFilterValues.markIds;
      const valuePairs: ValuePair[] = markIds.map((markId: string) => {
        const targetMark: MarkModel = marks.find((mark: MarkModel) => mark.id === markId);
        return {
          id: targetMark.id,
          value: targetMark.title
        };
      });
      return sortByProperty(valuePairs, ['value']);
    })
  );

  private readonly employees$: Observable<ValuePair[]> = combineLatest([
    this.availableFilterValues$,
    this.store.select(UsersState).pipe(filterNotNil())
  ]).pipe(
    map(([availableFilterValues, users]: [PlanningValidFilterValuesModel, UserShortModel[]]) => {
      const userIds: string[] = availableFilterValues.userIds;
      const valuePairs: ValuePair[] = userIds.map((userId: string) => {
        const targetUser: UserShortModel = users.find((user: UserShortModel) => user.id === userId);
        return {
          id: targetUser.id,
          value: getUserTextRepresentation(targetUser)
        };
      });
      return sortByProperty(valuePairs, ['value']);
    })
  );

  private readonly taskStatuses: ValuePair[] = Array.from(TASK_STATUSES.values()).map((taskStatus: TaskStatusInfo) => ({
    id: taskStatus.status,
    value: taskStatus.label
  }));

  public projectsAndStagesSettings: FilterSetting = {
    name: 'projectAndStage',
    label: 'Проект и этап',
    filterField: null,
    visibility: false,
    data$: null,
    selectedValues$: null
  };

  public onlyWithDatesInNewStatusCountSettings: FilterSetting = {
    name: 'onlyWithDatesInNewStatusCount',
    label: 'Акцептование',
    filterField: null,
    visibility: false,
    data$: null,
    selectedValues$: null
  };

  public filtersSettings: FilterSetting[] = [
    {
      name: 'mark',
      filterField: 'markIds',
      label: 'Марка',
      visibility: false,
      data$: this.marks$,
      selectedValues$: this.filter$.pipe(map((planningFilter: PlanningFilterModel) => planningFilter.markIds))
    },
    {
      name: 'employee',
      filterField: 'userIds',
      label: 'Исполнитель',
      visibility: false,
      data$: this.employees$,
      selectedValues$: this.filter$.pipe(map((planningFilter: PlanningFilterModel) => planningFilter.userIds))
    },
    {
      name: 'taskStatuses',
      filterField: 'taskStatuses',
      label: 'Статус задачи',
      visibility: false,
      data$: of(this.taskStatuses),
      selectedValues$: this.filter$.pipe(map((planningFilter: PlanningFilterModel) => planningFilter.taskStatuses))
    }
  ];

  constructor(private readonly store: Store, private readonly planningRowsService: PlanningRowsService) {
    this.setFiltersVisibility();
  }

  public setFilterValue(value: string[] | TaskStatus[], key: keyof PlanningFilterModel): void {
    const targetFilter: FilterSetting = this.filtersSettings.find(
      (filtersSetting: FilterSetting) => filtersSetting.filterField === key
    );
    targetFilter.selectedValues$
      .pipe(
        take(1),
        filter((selectedValues: string[]) => !isNullOrUndefined(selectedValues) || !isNullOrUndefined(value))
      )
      .subscribe(() => {
        this.planningRowsService.isLoading$.next(true);
        this.store.dispatch(new PlanningFilterActions.Update(value, key));
      });
  }

  public resetFilters(): void {
    this.store.dispatch(new PlanningFilterActions.Reset());
  }

  public toggleVisibility(setting: FilterSetting): void {
    this.filtersSettings = this.filtersSettings.map((filtersSetting: FilterSetting) => {
      if (filtersSetting.name !== setting.name) {
        return filtersSetting;
      }

      if (setting.visibility) {
        this.setFilterValue(null, setting.filterField);
      }

      return {
        ...filtersSetting,
        visibility: !setting.visibility
      };
    });
    this.saveFiltersVisibility([
      ...this.filtersSettings,
      this.projectsAndStagesSettings,
      this.onlyWithDatesInNewStatusCountSettings
    ]);
  }

  public toggleProjectAndStageVisibility(): void {
    if (this.projectsAndStagesSettings.visibility) {
      this.filter$
        .pipe(
          map((planningFilter: PlanningFilterModel) => planningFilter.projectIds),
          take(1),
          filter((selectedValues: string[]) => !isNullOrUndefined(selectedValues))
        )
        .subscribe(() => {
          this.planningRowsService.isLoading$.next(true);
          this.store.dispatch(new PlanningFilterActions.Update(null, 'projectIds'));
        });
      this.filter$
        .pipe(
          map((planningFilter: PlanningFilterModel) => planningFilter.stageIds),
          take(1),
          filter((selectedValues: string[]) => !isNullOrUndefined(selectedValues))
        )
        .subscribe(() => {
          this.planningRowsService.isLoading$.next(true);
          this.store.dispatch(new PlanningFilterActions.Update(null, 'stageIds'));
        });
    }
    this.projectsAndStagesSettings.visibility = !this.projectsAndStagesSettings.visibility;

    this.saveFiltersVisibility([
      ...this.filtersSettings,
      this.projectsAndStagesSettings,
      this.onlyWithDatesInNewStatusCountSettings
    ]);
  }

  public toggleOnlyWithDatesInNewStatusCountVisibility(): void {
    if (this.onlyWithDatesInNewStatusCountSettings.visibility) {
      this.filter$
        .pipe(
          map((planningFilter: PlanningFilterModel) => planningFilter.onlyWithDatesInNewStatusCount),
          take(1),
          filter((onlyWithDatesInNewStatusCount: boolean) => onlyWithDatesInNewStatusCount)
        )
        .subscribe(() => {
          this.planningRowsService.isLoading$.next(true);
          this.store.dispatch(new PlanningFilterActions.Update(false, 'onlyWithDatesInNewStatusCount'));
        });
    }
    this.onlyWithDatesInNewStatusCountSettings.visibility = !this.onlyWithDatesInNewStatusCountSettings.visibility;

    this.saveFiltersVisibility([
      ...this.filtersSettings,
      this.projectsAndStagesSettings,
      this.onlyWithDatesInNewStatusCountSettings
    ]);
  }

  private saveFiltersVisibility(settings: FilterSetting[]): void {
    const visibilitySettings: VisibilitySettingModel[] = settings.map((setting: FilterSetting) => {
      return { name: setting.name, visibility: setting.visibility };
    });
    this.saveUserSetting<PlanningFiltersVisibilityModel>(UserSettingKey.PlanningFiltersVisibility, {
      visibilitySettings
    });
  }

  private setFiltersVisibility(): void {
    this.store
      .selectOnce(UserSettingsState.getByKey<PlanningFiltersVisibilityModel>(UserSettingKey.PlanningFiltersVisibility))
      .pipe(filterNotNil())
      .subscribe((planningFiltersVisibility: PlanningFiltersVisibilityModel) => {
        this.filtersSettings = this.filtersSettings.map((filterSetting: FilterSetting) => {
          const visibilitySetting: VisibilitySettingModel = planningFiltersVisibility.visibilitySettings.find(
            (setting: VisibilitySettingModel) => setting.name === filterSetting.name
          );
          return { ...filterSetting, visibility: visibilitySetting.visibility };
        });
        const projectAndStagesVisibility: VisibilitySettingModel = planningFiltersVisibility.visibilitySettings.find(
          (setting: VisibilitySettingModel) => setting.name === this.projectsAndStagesSettings.name
        );
        // tslint:disable-next-line:max-line-length
        const onlyWithDatesInNewStatusCountVisibility: VisibilitySettingModel = planningFiltersVisibility.visibilitySettings.find(
          (setting: VisibilitySettingModel) => setting.name === this.onlyWithDatesInNewStatusCountSettings.name
        );
        if (!isNullOrUndefined(projectAndStagesVisibility)) {
          this.projectsAndStagesSettings = {
            ...this.projectsAndStagesSettings,
            visibility: projectAndStagesVisibility.visibility
          };
        }
        if (!isNullOrUndefined(onlyWithDatesInNewStatusCountVisibility)) {
          this.onlyWithDatesInNewStatusCountSettings = {
            ...this.onlyWithDatesInNewStatusCountSettings,
            visibility: onlyWithDatesInNewStatusCountVisibility.visibility
          };
        }
      });
  }

  private saveUserSetting<T>(key: UserSettingKey, data: T): void {
    const userSetting: UserSettingModel = {
      key,
      data
    };
    this.store.dispatch(new UserSettingsActions.SaveSetting(userSetting));
  }
}
