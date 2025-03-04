import { MarkEditorForm } from '@app/declarations';

export namespace MarkEditorActions {
  export class SetNewMark {
    public static readonly type: string = '[MarkEditor] Set New Mark';
    constructor(public folderId: string) {}
  }

  export class GetMark {
    public static readonly type: string = '[MarkEditor] Get Mark';
    constructor(public markId: string) {}
  }

  export class Save {
    public static readonly type: string = '[MarkEditor] Save';
    constructor(public formData: MarkEditorForm) {}
  }
}
