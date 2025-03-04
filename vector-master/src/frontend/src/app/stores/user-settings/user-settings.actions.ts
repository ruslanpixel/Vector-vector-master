import { UserSettingModel } from '@app/declarations';

export namespace UserSettingsActions {
  export class GetAll {
    public static readonly type: string = '[UserSettings] Get All';
  }

  export class SaveSetting {
    public static readonly type: string = '[UserSettings] Save Setting';
    constructor(public userSetting: UserSettingModel) {}
  }
}
