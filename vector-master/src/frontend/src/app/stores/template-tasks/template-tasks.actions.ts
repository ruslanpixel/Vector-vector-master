export namespace TemplateTasksActions {
  export class SetInitialState {
    public static readonly type: string = '[TemplateTasks] Set Initial State';
    constructor(public markId: string) {}
  }
}
