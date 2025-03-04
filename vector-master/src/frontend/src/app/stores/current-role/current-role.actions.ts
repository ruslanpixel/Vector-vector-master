import { RoleModel } from '@app/declarations';

export namespace CurrentRoleActions {
  export class Set {
    public static readonly type: string = '[CurrentRole] Set';
    constructor(public roleId: string) {}
  }

  export class SetNew {
    public static readonly type: string = '[CurrentRole] Set New';
  }

  export class Save {
    public static readonly type: string = '[Roles] Save';
    constructor(public role: Partial<RoleModel>) {}
  }

  export class Clear {
    public static readonly type: string = '[CurrentRole] Clear';
  }
}
