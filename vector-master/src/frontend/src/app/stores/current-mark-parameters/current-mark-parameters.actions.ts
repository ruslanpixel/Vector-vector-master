import { MarkParameterModel } from '@app/declarations';

export namespace CurrentMarkParametersActions {
  export class GetAll {
    public static readonly type: string = '[CurrentMarkParameters] Get All';
    constructor(public markId: string) {}
  }

  export class Add {
    public static readonly type: string = '[CurrentMarkParameters] Add';
    constructor(public fakeId: string) {}
  }

  export class Save {
    public static readonly type: string = '[CurrentMarkParameters] Save';
    constructor(public id: string, public parameter: MarkParameterModel, public resetValues: boolean) {}
  }

  export class Remove {
    public static readonly type: string = '[CurrentMarkParameters] Remove';
    constructor(public id: string) {}
  }

  export class SetEnabled {
    public static readonly type: string = '[CurrentMarkParameters] Set Enabled';
    constructor(public id: string, public markId: string, public isEnabled: boolean) {}
  }

  export class Clear {
    public static readonly type: string = '[CurrentMarkParameters] Clear';
  }
}
