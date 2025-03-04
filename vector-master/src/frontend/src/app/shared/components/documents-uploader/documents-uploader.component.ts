import { Component, EventEmitter, forwardRef, Output } from '@angular/core';
import { ControlValueAccessor, NG_VALUE_ACCESSOR } from '@angular/forms';
import { DocumentInfoModel, UploadingStateEnum } from '@app/declarations';
import { AttachedFile } from '@app/declarations/classes/common';
import { isNullOrUndefined } from '@app/functions';
import { AlertService, DocumentsRequestsService } from '@app/services';

/** @deprecated */
@Component({
  selector: 'app-documents-uploader',
  templateUrl: './documents-uploader.component.html',
  styleUrls: ['./documents-uploader.component.scss'],
  providers: [
    {
      provide: NG_VALUE_ACCESSOR,
      useExisting: forwardRef(() => DocumentsUploaderComponent),
      multi: true
    }
  ]
})
export class DocumentsUploaderComponent implements ControlValueAccessor {
  public get uploadedDocuments(): DocumentInfoModel[] {
    return this.filesToUpload.map((attachedFile: AttachedFile) => attachedFile.fileOnTheServer);
  }

  public get allDocumentsUploadedSuccessfully(): boolean {
    return this.filesToUpload.every(
      (document: AttachedFile) => document.uploadingState === UploadingStateEnum.Finished
    );
  }

  public get isSomeFilesNotUploaded(): boolean {
    return !this.isEmpty && !this.allDocumentsUploadedSuccessfully;
  }

  public get isEmpty(): boolean {
    return this.filesToUpload.length === 0;
  }

  public get hasValidValues(): boolean {
    return !this.isEmpty && this.allDocumentsUploadedSuccessfully;
  }
  public filesToUpload: AttachedFile[] = [];

  @Output()
  public changed: EventEmitter<UploadingStateEnum> = new EventEmitter<UploadingStateEnum>();

  private static readonly maxFileSize: number = 1024 * 1024 * 1024 * 1.5;

  constructor(
    private readonly documentsRequest: DocumentsRequestsService,
    private readonly alertService: AlertService
  ) {}

  public uploadFiles(fileList: FileList): void {
    const files: File[] = Array.from(fileList);

    const largeFile: File = files.find(file => file.size > DocumentsUploaderComponent.maxFileSize);
    if (!isNullOrUndefined(largeFile)) {
      this.alertService.error(`Размер файла "${largeFile.name}" больше 1,5 GB`);
      return;
    }

    for (const file of files) {
      this.uploadFile(file);
    }
  }

  public async uploadFile(file: File): Promise<void> {
    const newAttachment: AttachedFile = new AttachedFile(file);
    this.filesToUpload.push(newAttachment);

    this.notifyParentAboutChanges();
    await newAttachment.upload(this.documentsRequest);
    this.notifyParentAboutChanges();
  }

  public clear(): void {
    for (const file of this.filesToUpload) {
      this.removeFileFromList(file);
    }
  }

  public removeFileFromList(attachedFile: AttachedFile): void {
    switch (attachedFile.uploadingState) {
      case UploadingStateEnum.Finished:
        this.documentsRequest.delete(attachedFile.fileOnTheServer.id).subscribe();
        break;

      case UploadingStateEnum.Started:
        attachedFile.abortUpload();
        break;

      default:
    }

    const index: number = this.filesToUpload.indexOf(attachedFile);
    this.filesToUpload.splice(index, 1);

    this.notifyParentAboutChanges();
  }

  public registerOnChange(fn: (change: DocumentInfoModel[]) => void): void {
    this.propagateChange = fn;
  }

  public registerOnTouched(_: (change: DocumentInfoModel[]) => void): void {
    return;
  }

  public writeValue(_: DocumentInfoModel[]): void {
    return;
  }

  private notifyParentAboutChanges(): void {
    const status: UploadingStateEnum = this.allDocumentsUploadedSuccessfully
      ? UploadingStateEnum.Finished
      : UploadingStateEnum.Started;
    this.changed.emit(status);
    this.propagateChange(this.uploadedDocuments);
  }

  private propagateChange = (_: DocumentInfoModel[]): void => {
    return;
  };
}
