import { DocumentInfoModel } from '@app/declarations';
import { UploadingStateEnum } from '@app/declarations/enums/uploading-state.enum';
import { DocumentsRequestsService } from '@app/services';
import { Subscription } from 'rxjs';

/** @deprecated */
export class AttachedFile {
  private _uploadingState: UploadingStateEnum = UploadingStateEnum.NotStarted;
  private _fileOnTheServer: DocumentInfoModel = null;
  private _uploadSubscription: Subscription = null;

  public get uploadingState(): UploadingStateEnum {
    return this._uploadingState;
  }

  public get fileOnTheServer(): DocumentInfoModel {
    return this._fileOnTheServer;
  }

  public get size(): number {
    return this.file.size;
  }

  public get name(): string {
    return this.file.name;
  }

  constructor(private readonly file: File) {}

  // TODO: Replace argument with interface
  public upload(reqestService: DocumentsRequestsService): Promise<boolean> {
    this._uploadingState = UploadingStateEnum.Started;

    return new Promise<boolean>((resolve): void => {
      this._uploadSubscription = reqestService.postFile(this.file).subscribe(
        (response: DocumentInfoModel) => {
          this._fileOnTheServer = response;
          this._uploadingState = UploadingStateEnum.Finished;
          resolve(true);
        },
        () => {
          this._uploadingState = UploadingStateEnum.Failed;
          resolve(false);
        }
      );
    });
  }

  public abortUpload(): void {
    this._uploadingState = UploadingStateEnum.Aborted;
    this._uploadSubscription.unsubscribe();
  }
}
