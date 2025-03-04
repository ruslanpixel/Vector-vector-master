import {
  ChangeDetectionStrategy,
  Component,
  EventEmitter,
  Input,
  OnChanges,
  Output,
  SimpleChanges
} from '@angular/core';
import { DocumentInfoModel, UploadStatus } from '@app/declarations';
import { FileUpload } from '@app/declarations/classes/common';
import { isNonEmptyArray, isNullOrUndefined } from '@app/functions';
import { AlertService, DocumentsRequestsService } from '@app/services';
import { BehaviorSubject } from 'rxjs';
import { first } from 'rxjs/operators';

@Component({
  selector: 'app-file-uploader',
  templateUrl: './file-uploader.component.html',
  styleUrls: ['./file-uploader.component.scss'],
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class FileUploaderComponent implements OnChanges {
  @Input()
  public alreadyUploaded: DocumentInfoModel[];

  @Output()
  public uploadedFile: EventEmitter<DocumentInfoModel> = new EventEmitter<DocumentInfoModel>();

  @Output()
  public removedFile: EventEmitter<string> = new EventEmitter<string>();

  public readonly uploadsList$: BehaviorSubject<FileUpload[]> = new BehaviorSubject<FileUpload[]>([]);

  public readonly uploadStatus: typeof UploadStatus = UploadStatus;

  private readonly maxFileSize: number = 1024 * 1024 * 1024 * 1.5;

  constructor(
    private readonly documentsRequestsService: DocumentsRequestsService,
    private readonly alertService: AlertService
  ) {}

  public removeFile(removedUpload: FileUpload): void {
    this.uploadsList$.pipe(first()).subscribe((uploadsList: FileUpload[]) => {
      const newList: FileUpload[] = uploadsList.filter((upload: FileUpload) => upload.id !== removedUpload.id);
      this.uploadsList$.next(newList);
    });

    this.removedFile.emit(removedUpload.id);
  }

  public uploadFiles(fileList: FileList): void {
    const files: File[] = Array.from(fileList);

    const largeFile: File = files.find((file: File) => file.size > this.maxFileSize);
    if (!isNullOrUndefined(largeFile)) {
      this.alertService.error(`Размер файла "${largeFile.name}" больше 1,5 GB`);
      return;
    }

    files.forEach((file: File) => {
      this.uploadFile(file);
    });
  }
  public ngOnChanges(changes: SimpleChanges): void {
    this.addDocumentsToFileUploadList(changes.alreadyUploaded.currentValue);
  }

  private uploadFile(file: File): void {
    const newFileUpload: FileUpload = new FileUpload(file.name, file.size);
    this.uploadsList$.pipe(first()).subscribe((uploadsList: FileUpload[]) => {
      const newList: FileUpload[] = [...uploadsList, newFileUpload];
      this.uploadsList$.next(newList);
    });

    newFileUpload.uploading();
    this.documentsRequestsService.postFile(file).subscribe(
      (document: DocumentInfoModel) => {
        newFileUpload.completed(document.id);
        this.uploadedFile.emit(document);
      },
      () => newFileUpload.failed()
    );
  }

  private addDocumentsToFileUploadList(documents: DocumentInfoModel[]): void {
    if (isNullOrUndefined(documents) || !isNonEmptyArray(documents)) {
      return this.uploadsList$.next([]);
    }
    const alreadyUploadedList: FileUpload[] = documents.map((document: DocumentInfoModel) => {
      const newFileUpload: FileUpload = new FileUpload(document.name, document.size);
      newFileUpload.completed(document.id);
      return newFileUpload;
    });
    this.uploadsList$.next(alreadyUploadedList);
  }
}
