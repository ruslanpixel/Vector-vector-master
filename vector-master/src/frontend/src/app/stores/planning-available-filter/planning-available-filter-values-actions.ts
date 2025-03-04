import { PlanningValidFilterValuesModel } from '@app/declarations';

export namespace PlanningAvailableFilterValuesActions {
  export class Set {
    public static readonly type: string = '[PlanningValidFilterValues] Set';
    constructor(public validFilterValues: PlanningValidFilterValuesModel) {}
  }

  export class Clear {
    public static readonly type: string = '[PlanningValidFilterValues] Clear';
  }
}
