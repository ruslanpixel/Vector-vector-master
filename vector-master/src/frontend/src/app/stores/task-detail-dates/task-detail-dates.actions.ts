import { AcceptStatus, ActualTimeMultipleModel } from '@app/declarations';

export namespace TaskDetailDatesActions {
  export class Get {
    public static readonly type: string = '[TaskDetailDates] Get';
    constructor(public taskId: string, public userTaskId?: string) {}
  }

  export class SetDaysStatus {
    public static readonly type: string = '[TaskDetailDates] Set Days Status';
    constructor(public dates: Date[], public newStatus: AcceptStatus) {}
  }

  export class SetActualTime {
    public static readonly type: string = '[TaskDetailDates] Set Actual Status';
    constructor(public data: ActualTimeMultipleModel) {}
  }

  export class SetCommentsCount {
    public static readonly type: string = '[TaskDetailDates] Set Comments Count';
    constructor(public date: Date, public commentsCount: number) {}
  }

  export class Clear {
    public static readonly type: string = '[TaskDetailDates] Clear';
  }
}
