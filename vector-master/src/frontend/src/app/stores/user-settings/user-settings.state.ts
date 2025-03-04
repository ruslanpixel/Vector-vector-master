import { Injectable } from '@angular/core';
import { VOID } from '@app/constants';
import { UserSettingKey, UserSettingModel } from '@app/declarations';
import { isNullOrUndefined, mapToVoid, replaceOrAddItemByProperty, tapError } from '@app/functions';
import { UserSettingsRequestsService } from '@app/services';
import { Action, createSelector, State, StateContext } from '@ngxs/store';
import { Observable } from 'rxjs';
import { map } from 'rxjs/operators';

import { UserSettingsActions } from './user-settings.actions';

@State<UserSettingModel[]>({
  name: 'UserSettings',
  defaults: null
})
@Injectable()
export class UserSettingsState {
  constructor(private readonly userSettingsRequestsService: UserSettingsRequestsService) {}

  @Action(UserSettingsActions.GetAll)
  public getAll(context: StateContext<UserSettingModel[]>): Observable<void> {
    return this.userSettingsRequestsService.getAll().pipe(
      map((userSettings: UserSettingModel[]) => {
        context.setState(userSettings);
        return VOID;
      })
    );
  }

  @Action(UserSettingsActions.SaveSetting)
  public saveSetting(
    context: StateContext<UserSettingModel[]>,
    actionPayload: UserSettingsActions.SaveSetting
  ): Observable<void> {
    const currentState: UserSettingModel[] = context.getState();
    context.setState(replaceOrAddItemByProperty(actionPayload.userSetting, 'key'));

    return this.userSettingsRequestsService.put(actionPayload.userSetting.key, actionPayload.userSetting).pipe(
      tapError(() => context.setState(currentState)),
      mapToVoid()
    );
  }

  public static getByKey<UserSettingT>(
    userSettingKey: UserSettingKey
  ): (userSettings: UserSettingModel[]) => UserSettingT {
    return createSelector([UserSettingsState], (userSettings: UserSettingModel[]) => {
      const setting: UserSettingModel = userSettings.find(
        (userSetting: UserSettingModel) => userSetting.key === userSettingKey
      );
      return !isNullOrUndefined(setting) ? setting.data : null;
    });
  }
}
