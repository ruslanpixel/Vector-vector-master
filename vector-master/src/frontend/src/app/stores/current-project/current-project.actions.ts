export namespace CurrentProjectActions {
  export class Get {
    public static readonly type: string = '[CurrentProject] Get';
    constructor(public projectId: string) {}
  }

  export class Clear {
    public static readonly type: string = '[CurrentProject] Clear';
  }
}
