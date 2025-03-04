import { ActualTimeMultipleModel, TaskStatus } from '@app/declarations';

export namespace TaskCardsActions {
  export class Get {
    public static readonly type: string = '[TaskCards] Get';
  }

  export class ChangeCardStatus {
    public static readonly type: string = '[TaskCards] Change Card Status';
    constructor(
      public userTaskId: string,
      public oldStatus: TaskStatus,
      public newStatus: TaskStatus,
      public message: string
    ) {}
  }

  export class UpdateTotalActualTime {
    public static readonly type: string = '[TaskCards] Update Total Actual Time';
    constructor(public userTaskId: string, public deltaMinutes: number) {}
  }

  export class UpdateTotalActualTimeWithRequest {
    public static readonly type: string = '[TaskCards] Update Total Actual Time With Request';
    constructor(public actualTimeForBackend: ActualTimeMultipleModel, public deltaMinutes: number) {}
  }

  export class UpdateDatesInDeclinedStatusCount {
    public static readonly type: string = '[TaskCards] Update Dates In Declined Status Count';
    constructor(public userTaskId: string, public count: number) {}
  }

  export class Clear {
    public static readonly type: string = '[TaskCards] Clear';
  }
}
