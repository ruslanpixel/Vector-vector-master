import { PlanningLegendModel, PlanningLegendUserTaskModel, StageMarkStatus, TaskStatus } from '@app/declarations';

export namespace PlanningLegendActions {
  export class Set {
    public static readonly type: string = '[PlanningLegend] Set';
    constructor(public legend: PlanningLegendModel) {}
  }

  export class RemoveUserTask {
    public static readonly type: string = '[PlanningLegend] Remove User Task';
    constructor(public taskId: string) {}
  }

  export class AddUserTask {
    public static readonly type: string = '[PlanningLegend] Add User Task';
    constructor(public userTask: PlanningLegendUserTaskModel, public stageMarkId: string) {}
  }

  export class UpdateUserTask {
    public static readonly type: string = '[PlanningLegend] Update User Task';
    constructor(public userTask: PlanningLegendUserTaskModel) {}
  }

  export class UpdateUserTaskStatus {
    public static readonly type: string = '[PlanningLegend] Update User Task Status';
    constructor(public taskId: string, public status: TaskStatus) {}
  }

  export class UpdateUserTaskDatesInNewStatusCount {
    public static readonly type: string = '[PlanningLegend] Update User Task Dates In New Status Count';
    constructor(public taskId: string, public count: number) {}
  }

  export class UpdateStageMarkStatus {
    public static readonly type: string = '[PlanningLegend] Update Stage Mark Status';
    constructor(public stageMarkId: string, public status: StageMarkStatus) {}
  }

  export class Clear {
    public static readonly type: string = '[PlanningLegend] Clear';
  }
}
