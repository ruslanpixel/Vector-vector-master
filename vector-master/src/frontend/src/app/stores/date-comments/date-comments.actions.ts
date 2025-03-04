import { CreateDateCommentModel } from '@app/declarations';

export namespace DateCommentsActions {
  export class GetForDate {
    public static readonly type: string = '[DateComments] Get For Date';
    constructor(public userTaskId: string, public date: Date) {}
  }

  export class CreateForDate {
    public static readonly type: string = '[DateComments] Create For Date';
    constructor(public taskId: string, public createDateCommentData: CreateDateCommentModel) {}
  }

  export class Clear {
    public static readonly type: string = '[DateComments] Clear';
  }
}
