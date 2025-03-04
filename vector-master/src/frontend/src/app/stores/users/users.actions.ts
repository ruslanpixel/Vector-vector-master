import { RoleModel } from '@app/declarations';

export namespace UsersActions {
  export class GetAll {
    public static readonly type: string = '[Users] Get All';
  }

  export class AttachRole {
    public static readonly type: string = '[Users] Attach Role';
    constructor(public userId: string, public role: RoleModel, public withRequest: boolean = true) {}
  }

  export class DetachRole {
    public static readonly type: string = '[Users] Detach Role';
    constructor(public userId: string, public role: RoleModel, public withRequest: boolean = true) {}
  }
}
