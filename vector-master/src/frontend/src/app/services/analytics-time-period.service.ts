import { Injectable } from '@angular/core';
import { AnalyticsSelectedTimePeriodModel, Duration, UserSettingKey, UserSettingModel } from '@app/declarations';
import { convertDateForBackend, dateClearTime, filterNotNil } from '@app/functions';
import { UserSettingsActions } from '@app/stores/user-settings/user-settings.actions';
import { UserSettingsState } from '@app/stores/user-settings/user-settings.state';
import { Store } from '@ngxs/store';
import { addMonths } from 'date-fns';
import { BehaviorSubject } from 'rxjs';

@Injectable()
export class AnalyticsTimePeriodService {
  public readonly timePeriod$: BehaviorSubject<Duration> = new BehaviorSubject({
    start: dateClearTime(new Date()),
    end: addMonths(dateClearTime(new Date()), 1)
  });

  constructor(private readonly store: Store) {
    this.setTimePeriodFromUserSettings();
  }
  public setTimePeriod(timePeriod: Duration): void {
    this.timePeriod$.next(timePeriod);
    this.saveTimePeriodToUserSettings(timePeriod);
  }

  private saveTimePeriodToUserSettings(timePeriod: Duration): void {
    const userSetting: UserSettingModel = {
      key: UserSettingKey.AnalyticsSelectedTimePeriod,
      data: {
        duration: {
          start: convertDateForBackend(timePeriod.start),
          end: convertDateForBackend(timePeriod.end)
        }
      }
    };
    this.store.dispatch(new UserSettingsActions.SaveSetting(userSetting));
  }

  private setTimePeriodFromUserSettings(): void {
    this.store
      .selectOnce(
        UserSettingsState.getByKey<AnalyticsSelectedTimePeriodModel>(UserSettingKey.AnalyticsSelectedTimePeriod)
      )
      .pipe(filterNotNil())
      .subscribe((analyticsSelectedTimePeriod: AnalyticsSelectedTimePeriodModel) => {
        const clearedTimePeriod: Duration = {
          start: dateClearTime(analyticsSelectedTimePeriod.duration.start),
          end: dateClearTime(analyticsSelectedTimePeriod.duration.end)
        };
        this.timePeriod$.next(clearedTimePeriod);
      });
  }
}
