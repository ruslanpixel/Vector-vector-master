import { UploadStatus } from '../../enums';

export class FileUpload {
  public status: UploadStatus;
  public id: string;

  constructor(public name: string, public size: number) {
    this.status = UploadStatus.NotStarted;
  }

  public uploading(): void {
    this.status = UploadStatus.Uploading;
  }

  public completed(id: string): void {
    this.id = id;
    this.status = UploadStatus.Done;
  }

  public failed(): void {
    this.status = UploadStatus.Error;
  }
}
