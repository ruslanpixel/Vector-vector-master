import { ServiceTaskModel } from '@app/declarations';

export namespace ServiceTasksActions {
  export class GetAll {
    public static readonly type: string = '[ServiceTasks] Get All';
  }

  export class Create {
    public static readonly type: string = '[ServiceTasks] Create';
    constructor(public serviceTask: ServiceTaskModel) {}
  }

  export class Edit {
    public static readonly type: string = '[ServiceTasks] Edit';
    constructor(public serviceTask: ServiceTaskModel) {}
  }

  export class Delete {
    public static readonly type: string = '[ServiceTasks] Delete';
    constructor(public serviceTaskId: string) {}
  }
}
