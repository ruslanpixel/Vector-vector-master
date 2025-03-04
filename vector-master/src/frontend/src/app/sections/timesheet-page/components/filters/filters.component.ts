import { ChangeDetectionStrategy, Component, OnDestroy, ViewEncapsulation } from '@angular/core';
import { FormControl, FormGroup } from '@angular/forms';
import {
  MarkModel,
  TimesheetFilter,
  TimesheetFilterModel,
  TimesheetValidFilterValuesModel,
  UserSettingKey,
  UserSettingModel,
  UserShortModel,
  ValuePair
} from '@app/declarations';
import { distinctUntilSerializedChanged, filterNotNil, getUserTextRepresentation } from '@app/functions';
import {
  MarksTreeState,
  TaskCardsActions,
  TaskCardsState,
  UserSettingsActions,
  UserSettingsState,
  UsersState
} from '@app/stores';
import { SelectOption } from '@meistersoft/pupakit/internal/api';
import { Store } from '@ngxs/store';
import { combineLatest, Observable, Subscription } from 'rxjs';
import { debounceTime, map, shareReplay } from 'rxjs/operators';

interface FiltersVisibility {
  authors: boolean;
  duration: boolean;
  projects: boolean;
  marks: boolean;
}

@Component({
  selector: 'app-filters',
  templateUrl: './filters.component.html',
  styleUrls: ['./filters.component.scss'],
  encapsulation: ViewEncapsulation.Emulated,
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class FiltersComponent implements OnDestroy {
  public filtersVisibility: FiltersVisibility = {
    authors: false,
    duration: false,
    projects: false,
    marks: false
  };

  public get allFiltersSelected(): boolean {
    return Object.keys(this.filtersVisibility).every((key: string) => this.filtersVisibility[key]);
  }

  private readonly validFilterValues$: Observable<TimesheetValidFilterValuesModel> = this.store
    .select(TaskCardsState.getAvailableFilters())
    .pipe(filterNotNil());

  public readonly availableFilterValues$: Observable<TimesheetFilter> = combineLatest([
    this.validFilterValues$,
    this.store.select(UsersState).pipe(filterNotNil()),
    this.store.select(MarksTreeState.getMarks()).pipe(filterNotNil())
  ]).pipe(
    map(([validFilterValues, users, marks]: [TimesheetValidFilterValuesModel, UserShortModel[], MarkModel[]]) => {
      const projectOptions: SelectOption[] = validFilterValues.projects.map((project: ValuePair) => ({
        value: project.id,
        caption: project.value
      }));

      const markOptions: SelectOption[] = [];
      const authorOptions: SelectOption[] = [];

      for (const markId of validFilterValues.markIds) {
        const markInfo: MarkModel = marks.find((mark: MarkModel) => mark.id === markId);
        markOptions.push({
          value: markInfo?.id,
          caption: markInfo?.title
        });
      }

      for (const authorId of validFilterValues.authorIds) {
        const userInfo: UserShortModel = users.find((user: UserShortModel) => user.id === authorId);
        authorOptions.push({
          value: userInfo?.id,
          caption: getUserTextRepresentation(userInfo)
        });
      }

      return {
        projects: projectOptions,
        marks: markOptions,
        authors: authorOptions
      };
    }),
    shareReplay(1)
  );

  public readonly form: FormGroup = new FormGroup({
    authorIds: new FormControl([]),
    duration: new FormControl(),
    projectIds: new FormControl([]),
    markIds: new FormControl([])
  });

  private readonly subsctiption: Subscription = new Subscription();

  constructor(private readonly store: Store) {
    this.setFiltersVisibility();
    this.setFiltersValue();
    this.subsctiption.add(this.handleFormValueChanges());
  }

  public ngOnDestroy(): void {
    this.subsctiption.unsubscribe();
  }

  public clearFilterValues(): void {
    this.form.setValue({
      duration: null,
      authorIds: [],
      markIds: [],
      projectIds: []
    });
  }

  public toggleFilterVisibility(key: keyof FiltersVisibility): void {
    const newValue: boolean = !this.filtersVisibility[key];
    if (!newValue) {
      this.clearFilterValue(key);
    }
    this.filtersVisibility[key] = newValue;

    this.saveFiltersVisibility(this.filtersVisibility);
  }

  public toggleFiltersVisibility(): void {
    const keys: string[] = Object.keys(this.filtersVisibility);

    const allVisible: boolean = this.allFiltersSelected;
    const newValue: boolean = !allVisible;

    for (const key of keys) {
      if (!newValue) {
        this.clearFilterValue(key);
      }
      this.filtersVisibility[key] = newValue;
    }

    this.saveFiltersVisibility(this.filtersVisibility);
  }

  private clearFilterValue(key: string): void {
    if (!FiltersComponent.isKeyOfFiltersVisibility(key)) {
      return;
    }
    switch (key) {
      case 'duration':
        this.form.get('duration').setValue(null);
        return;
      case 'authors':
        this.form.get('authorIds').setValue([]);
        return;
      case 'marks':
        this.form.get('markIds').setValue([]);
        return;
      case 'projects':
        this.form.get('projectIds').setValue([]);
        return;
      default:
        return;
    }
  }

  private handleFormValueChanges(): Subscription {
    return this.form.valueChanges
      .pipe(debounceTime(300), distinctUntilSerializedChanged())
      .subscribe((value: TimesheetFilterModel) => {
        this.saveFiltersValue(value);
        this.store.dispatch(new TaskCardsActions.Get());
      });
  }

  private saveFiltersVisibility(filtersVisibility: FiltersVisibility): void {
    this.saveUserSetting<FiltersVisibility>(UserSettingKey.TimesheetFiltersVisibility, filtersVisibility);
  }

  private saveFiltersValue(filtersValue: TimesheetFilterModel): void {
    this.saveUserSetting<TimesheetFilterModel>(UserSettingKey.TimesheetFiltersValue, filtersValue);
  }

  private setFiltersVisibility(): void {
    this.store
      .selectOnce(UserSettingsState.getByKey<FiltersVisibility>(UserSettingKey.TimesheetFiltersVisibility))
      .pipe(filterNotNil())
      .subscribe((filtersVisibility: FiltersVisibility) => {
        this.filtersVisibility = filtersVisibility;
      });
  }

  private setFiltersValue(): void {
    this.store
      .selectOnce(UserSettingsState.getByKey<TimesheetFilterModel>(UserSettingKey.TimesheetFiltersValue))
      .pipe(filterNotNil())
      .subscribe((filtersValue: TimesheetFilterModel) => {
        this.form.setValue(filtersValue);
      });
  }

  private saveUserSetting<T>(key: UserSettingKey, data: T): void {
    const userSetting: UserSettingModel = {
      key,
      data
    };
    this.store.dispatch(new UserSettingsActions.SaveSetting(userSetting));
  }

  private static isKeyOfFiltersVisibility(key: string): key is keyof FiltersVisibility {
    return key === 'authors' || key === 'duration' || key === 'projects' || key === 'marks';
  }
}
