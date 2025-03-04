import { RoleModel } from '@app/declarations';

export namespace RolesActions {
  export class GetAll {
    public static readonly type: string = '[Roles] Get All';
  }

  export class Create {
    public static readonly type: string = '[Roles] Create';
    constructor(public role: RoleModel) {}
  }

  export class Update {
    public static readonly type: string = '[Roles] Update';
    constructor(public role: RoleModel) {}
  }

  export class Delete {
    public static readonly type: string = '[Roles] Delete';
    constructor(public roleId: string) {}
  }
}
