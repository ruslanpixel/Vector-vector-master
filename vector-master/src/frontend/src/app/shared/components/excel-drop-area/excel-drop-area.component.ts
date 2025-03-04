import { Component, EventEmitter, Input, Output } from '@angular/core';
import { AlertService } from '@app/services';

@Component({
  selector: 'app-excel-drop-area',
  templateUrl: './excel-drop-area.component.html',
  styleUrls: ['./excel-drop-area.component.scss']
})
export class ExcelDropAreaComponent {
  public file: File;

  @Input()
  public loading: boolean = false;

  @Output()
  public setFile: EventEmitter<File> = new EventEmitter<File>();

  @Output()
  public clear: EventEmitter<void> = new EventEmitter<void>();

  private readonly allowedTypes: string[] = [
    'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet',
    'application/vnd.ms-excel'
  ];
  private readonly maxFileSize: number = 1024 * 1024 * 8;

  constructor(private readonly alert: AlertService) {}

  public setFileHandler(files: FileList): void {
    const file: File = files[0];
    if (file.size > this.maxFileSize) {
      this.alert.error('Слишком большой файл');
      return;
    }
    if (!this.allowedTypes.includes(file.type)) {
      this.alert.error('Неверный тип файла');
      return;
    }
    this.file = file;
    this.setFile.emit(this.file);
  }

  public clearHandler(): void {
    this.file = undefined;
    this.setFile.emit();
  }
}
