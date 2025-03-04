import { Duration, PlannedTimeMultipleModel, PlanningDate, ServiceTaskTimeModel } from '@app/declarations';

export namespace PlanningTimeFundActions {
  export class GetByDuration {
    public static readonly type: string = '[PlanningTimeFund] Get By Duration';
    constructor(public duration: Duration) {}
  }

  export class SetPlannedMinutes {
    public static readonly type: string = '[PlanningTimeFund] Set Planned Minutes';
    constructor(public plannedParams: PlannedTimeMultipleModel) {}
  }

  export class SetServiceTaskPlannedMinutes {
    public static readonly type: string = '[PlanningTimeFund] Set Service Task Planned Minutes';
    constructor(public plannedParams: ServiceTaskTimeModel) {}
  }

  export class RemovePlanningDataItemDates {
    public static readonly type: string = '[PlanningTimeFund] Remove Planning Data Item Dates';
    constructor(public userId: string, public dates: PlanningDate[]) {}
  }

  export class Clear {
    public static readonly type: string = '[PlanningTimeFund] Clear';
  }
}
