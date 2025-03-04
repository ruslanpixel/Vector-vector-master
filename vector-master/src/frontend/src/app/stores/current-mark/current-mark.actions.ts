import { MarkDetailModel } from '@app/declarations';

export namespace CurrentMarkActions {
  export class Get {
    public static readonly type: string = '[CurrentMark] Get';
    constructor(public markId: string) {}
  }

  export class Update {
    public static readonly type: string = '[CurrentMark] Update';
    constructor(public markId: string, public updatedData: Partial<MarkDetailModel>) {}
  }

  export class Clear {
    public static readonly type: string = '[CurrentMark] Clear';
  }
}
