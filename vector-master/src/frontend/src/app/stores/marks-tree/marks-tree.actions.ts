import { FolderModel, MarkModel, MarkTreeModel, PartMarkNodeModel } from '@app/declarations';

export namespace MarksTreeActions {
  export class Get {
    public static readonly type: string = '[MarksTree] Get';
  }

  export class AddFolder {
    public static readonly type: string = '[MarksTree] Add Folder';
    constructor(public folderName: string, public parentFolderId: string = null) {}
  }

  export class UpdateFolder {
    public static readonly type: string = '[MarksTree] Update Folder';
    constructor(public folderId: string, public updatedData: FolderModel) {}
  }

  export class DeleteFolder {
    public static readonly type: string = '[MarksTree] Delete Folder';
    constructor(public folderId: string) {}
  }

  export class AddMark {
    public static readonly type: string = '[MarksTree] Add Mark';
    constructor(public mark: MarkModel) {}
  }

  export class UpdateMark {
    public static readonly type: string = '[MarksTree] Update Mark';
    constructor(public markId: string, public updatedMark: Partial<MarkTreeModel>) {}
  }

  export class DeleteMark {
    public static readonly type: string = '[MarksTree] Delete Mark';
    constructor(public markId: string, public withRequest: boolean = false) {}
  }

  export class AddPartMark {
    public static readonly type: string = '[MarksTree] Add Part Mark';
    constructor(public markId: string) {}
  }

  export class UpdatePartMark {
    public static readonly type: string = '[MarksTree] Update Part Mark';
    constructor(public partMarkId: string, public updatedPartMark: Partial<PartMarkNodeModel>) {}
  }

  export class DeletePartMark {
    public static readonly type: string = '[MarksTree] Delete Part Mark';
    constructor(public partMarkId: string, public markId: string) {}
  }

  export class UpdateStageMarkCountById {
    public static readonly type: string = '[MarksTree] Update Stage Mark Count By Id';
    constructor(public entityId: string) {}
  }

  export class Clear {
    public static readonly type: string = '[MarksTree] Clear';
  }
}
