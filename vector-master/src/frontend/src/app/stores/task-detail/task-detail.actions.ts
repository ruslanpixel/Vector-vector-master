import { TaskDetailNewStateAction, TaskUpdateModel } from '@app/declarations';
import { TaskStatus } from '@app/declarations/enums/task-status.enum';
import { TaskPerformerModel } from '@app/declarations/models/task-performer.model';

export namespace TaskDetailActions {
  export class SetNewState {
    public static readonly type: string = '[TaskDetail] Set New State';
    constructor(public data: TaskDetailNewStateAction) {}
  }

  export class GetDetails {
    public static readonly type: string = '[TaskDetail] Get Details';
    constructor(public taskId: string) {}
  }

  export class SetStatus {
    public static readonly type: string = '[TaskDetail] Set Status';
    constructor(public status: TaskStatus) {}
  }

  /** @deprecated needs refactoring */
  export class SetName {
    public static readonly type: string = '[TaskDetail] Set Name';
    constructor(public taskName: string) {}
  }

  export class SetPerformer {
    public static readonly type: string = '[TaskDetail] Set Performer';
    constructor(public taskPerformer: TaskPerformerModel) {}
  }

  export class Update {
    public static readonly type: string = '[TaskDetail] Update';
    constructor(public task: TaskUpdateModel) {}
  }

  export class Reset {
    public static readonly type: string = '[TaskDetail] Reset';
  }
}
