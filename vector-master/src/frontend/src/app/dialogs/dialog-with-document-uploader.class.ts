import { UploadingStateEnum } from '@app/declarations';
import { DialogWithDocumentUploaderInterface } from '@app/declarations/interfaces/dialog-with-document-uploader.interface';

export class DialogWithDocumentUploader implements DialogWithDocumentUploaderInterface {
  public allDocumentsUploaded: boolean = true;

  public uploadingStatusChangedHandler(status: UploadingStateEnum): void {
    this.allDocumentsUploaded = status === UploadingStateEnum.Finished;
  }
}
