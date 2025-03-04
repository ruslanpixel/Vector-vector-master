import { DocumentInfoModel, Duration, StageMarkStatus } from '@app/declarations';

export namespace StageMarkDetailActions {
  export class GetById {
    public static readonly type: string = '[StageMarkDetail] Get By ID';
    constructor(public stageMarkId: string) {}
  }

  export class Clear {
    public static readonly type: string = '[StageMarkDetail] Clear';
  }

  export class AddDocument {
    public static readonly type: string = '[StageMarkDetail] Add Document';
    constructor(public document: DocumentInfoModel) {}
  }

  export class RemoveDocumentById {
    public static readonly type: string = '[StageMarkDetail] Remove Document by ID';
    constructor(public documentId: string) {}
  }

  export class UpdateTeams {
    public static readonly type: string = '[StageMarkDetail] Update Teams by ID';
    constructor(public teamIds: string[]) {}
  }

  export class UpdateStatus {
    public static readonly type: string = '[StageMarkDetail] Update Status by ID';
    constructor(public status: StageMarkStatus) {}
  }

  export class UpdateDescriptionDateRange {
    public static readonly type: string = '[StageMarkDetail] Update Description And DateRange';
    constructor(public description: string, public dateRange: Duration) {}
  }

  export class UpdateLabor {
    public static readonly type: string = '[StageMarkDetail] Update Labor';
    constructor(public labor: number) {}
  }

  export class SaveAndClearState {
    public static readonly type: string = '[StageMarkDetail] Save And Clear State';
  }
}
