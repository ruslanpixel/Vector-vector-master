import { DocumentInfoModel } from '@app/declarations/models/document-info.model';
import { MasterStageMarkCurrentMarkModel } from '@app/declarations/models/master-stage-mark-current-mark.model';

export namespace CurrentMasterStageMarkActions {
  export class SetInitialState {
    public static readonly type: string = '[CurrentMasterStageMark] Set Initial State';
    constructor(public stageMark: MasterStageMarkCurrentMarkModel) {}
  }

  export class Update {
    public static readonly type: string = '[CurrentMasterStageMark] Update';
    constructor(public updatedStageMark: Partial<MasterStageMarkCurrentMarkModel>) {}
  }

  export class AddDocument {
    public static readonly type: string = '[CurrentMasterStageMark] Add Document';
    constructor(public document: DocumentInfoModel) {}
  }

  export class RemoveDocumentById {
    public static readonly type: string = '[CurrentMasterStageMark] Remove Document by ID';
    constructor(public documentId: string) {}
  }

  export class Reset {
    public static readonly type: string = '[CurrentMasterStageMark] Reset';
  }
}
