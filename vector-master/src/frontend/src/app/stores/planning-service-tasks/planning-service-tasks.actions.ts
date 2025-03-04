import { Duration, ServiceTaskTimeModel } from '@app/declarations';

export namespace PlanningServiceTasksActions {
  export class GetByDuration {
    public static readonly type: string = '[PlanningServiceTasks] Get By Duration';
    constructor(public duration: Duration) {}
  }

  export class SetPlannedMinutes {
    public static readonly type: string = '[PlanningServiceTasks] Set Planned Minutes';
    constructor(public plannedParams: ServiceTaskTimeModel) {}
  }

  export class AddServiceTask {
    public static readonly type: string = '[PlanningServiceTasks] Add Service Task';
    constructor(public userId: string, public serviceTaskId: string) {}
  }

  export class RemoveServiceTask {
    public static readonly type: string = '[PlanningServiceTasks] Remove Service Task';
    constructor(public userId: string, public serviceTaskId: string, public dates: Date[]) {}
  }

  export class Clear {
    public static readonly type: string = '[PlanningServiceTasks] Clear';
  }
}
