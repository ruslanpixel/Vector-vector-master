import {
  ChangeMultipleDayStatusModel,
  PlannedTimeMultipleModel,
  PlanningDataModel,
  PlanningFilterModel
} from '@app/declarations';

export namespace PlanningDataActions {
  export class Get {
    public static readonly type: string = '[PlanningData] Get';
    constructor(public filterData: PlanningFilterModel) {}
  }

  export class SetPlannedMinutes {
    public static readonly type: string = '[PlanningData] Set Planned Hours';
    constructor(public plannedParams: PlannedTimeMultipleModel) {}
  }

  export class SetActualMinutes {
    public static readonly type: string = '[PlanningData] Set Actual Hours';
    constructor(public taskId: string, public userTaskId: string, public dates: Date[], public deltaMinutes: number) {}
  }

  export class SetDaysStatus {
    public static readonly type: string = '[PlanningData] Set Days Status';
    constructor(public data: ChangeMultipleDayStatusModel, public withRequest: boolean = true) {}
  }

  export class SetCommentsCount {
    public static readonly type: string = '[PlanningData] Set Comments Count';
    constructor(public taskId: string, public userTaskId: string, public date: Date, public commentsCount: number) {}
  }

  export class ClearUserTaskTime {
    public static readonly type: string = '[PlanningData] Clear User Task Time From Today';
    constructor(public userId: string, public userTaskId: string, public date: Date = null) {}
  }

  export class UndoDayStatusChanges {
    public static readonly type: string = '[PlanningData] Undo Day Status Changes';
    constructor(
      public taskId: string,
      public snapshot: PlanningDataModel,
      public undoData: ChangeMultipleDayStatusModel[]
    ) {}
  }

  export class Clear {
    public static readonly type: string = '[PlanningData] Clear';
  }
}
