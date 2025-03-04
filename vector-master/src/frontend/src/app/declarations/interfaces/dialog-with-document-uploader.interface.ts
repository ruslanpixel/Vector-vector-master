import { UploadingStateEnum } from '../enums';

export interface DialogWithDocumentUploaderInterface {
  allDocumentsUploaded: boolean;
  uploadingStatusChangedHandler(status: UploadingStateEnum): void;
}
