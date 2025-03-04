import { Duration } from '@app/declarations';

export namespace PerformerSelectActions {
  export class SetInitialState {
    public static readonly type: string = '[PerformerSelect] Set Initial State';
    constructor(public stageMarkId: string, public duration: Duration, public currentPerformerId: string) {}
  }

  export class Clear {
    public static readonly type: string = '[PerformerSelect] Clear';
  }
}
