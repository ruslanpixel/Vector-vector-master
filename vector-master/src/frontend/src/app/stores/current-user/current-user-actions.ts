import { RoleModel } from '@app/declarations';

export namespace CurrentUserActions {
  export class Get {
    public static readonly type: string = '[CurrentUser] Get';
  }

  export class AttachRole {
    public static readonly type: string = '[CurrentUser] Attach Role';
    constructor(public userId: string, public role: RoleModel) {}
  }
}
