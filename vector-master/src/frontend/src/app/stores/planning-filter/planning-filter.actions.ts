import { Duration, PlanningFilterModel, TaskStatus } from '@app/declarations';

export namespace PlanningFilterActions {
  export class Update {
    public static readonly type: string = '[PlanningFilter] Update';
    constructor(public value: Duration | string[] | TaskStatus[] | boolean, public key: keyof PlanningFilterModel) {}
  }

  export class Set {
    public static readonly type: string = '[PlanningFilter] Set';
  }

  export class Reset {
    public static readonly type: string = '[PlanningFilter] Reset';
  }

  export class Clear {
    public static readonly type: string = '[PlanningFilter] Clear';
  }
}
