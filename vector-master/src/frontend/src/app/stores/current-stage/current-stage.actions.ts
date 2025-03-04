export namespace CurrentStageActions {
  export class Get {
    public static readonly type: string = '[CurrentStage] Get';
    constructor(public stageId: string) {}
  }

  export class Clear {
    public static readonly type: string = '[CurrentStage] Clear';
  }
}
