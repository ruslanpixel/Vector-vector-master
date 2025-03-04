import { Component, EventEmitter, Input, Output } from '@angular/core';
import { isNullOrUndefined } from '@app/functions';
import { Observable } from 'rxjs';

@Component({
  selector: 'app-image-uploader',
  templateUrl: './image-uploader.component.html',
  styleUrls: ['./image-uploader.component.scss']
})
export class ImageUploaderComponent {
  @Input() public uploaderImageCallback: (file: File) => Observable<void>;

  @Output()
  public uploaded: EventEmitter<void> = new EventEmitter<void>();

  @Output()
  public uploading: EventEmitter<void> = new EventEmitter<void>();

  @Output()
  public error: EventEmitter<string> = new EventEmitter<string>();

  public uploadingState: boolean = false;

  public file: File;

  public uploadFile(fileList: FileList): void {
    this.uploadingState = true;
    this.uploading.emit();
    this.file = fileList[0];
    const error: string = this.validateFile();
    if (!isNullOrUndefined(error)) {
      this.uploadingState = false;
      this.error.emit(error);
    }
    this.uploaderImageCallback(this.file).subscribe(
      () => {
        this.uploaded.emit();
      },
      () => {
        this.uploadingState = false;
        this.error.emit('Ошибка загрузки изображения');
      }
    );
  }

  private validateFile(): string {
    const typeRegExp: RegExp = new RegExp('image\\/.*');
    if (!typeRegExp.test(this.file.type)) {
      return 'Неверный тип файла';
    }
    if (this.file.size > 20 * 1024 * 1024) {
      return 'Слишком большое изображение';
    }
    return undefined;
  }
}
