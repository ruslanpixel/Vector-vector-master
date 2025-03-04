import { Duration } from '@app/declarations';
import { MasterStageMarkCurrentMarkModel } from '@app/declarations/models/master-stage-mark-current-mark.model';

export namespace MasterStageMarkActions {
  export class SetInitialState {
    public static readonly type: string = '[MasterStageMark] Set Initial State';
  }

  export class SetProjectId {
    public static readonly type: string = '[MasterStageMark] Set Project ID';
    constructor(public projectId: string) {}
  }

  export class SetStageId {
    public static readonly type: string = '[MasterStageMark] Set Stage ID';
    constructor(public stageId: string) {}
  }

  export class ToggleMarks {
    public static readonly type: string = '[MasterStageMark] Toggle Marks';
    constructor(public markId: string, public markName: string, public dateRange: Duration) {}
  }

  export class UpdateMark {
    public static readonly type: string = '[MasterStageMark] Update Mark';
    constructor(public updatedMark: MasterStageMarkCurrentMarkModel) {}
  }

  export class Clear {
    public static readonly type: string = '[MasterStageMark] Clear';
  }
}
