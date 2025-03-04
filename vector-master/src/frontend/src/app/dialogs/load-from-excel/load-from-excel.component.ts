import { Component, Inject } from '@angular/core';
import { MAT_DIALOG_DATA, MatDialogRef } from '@angular/material/dialog';
import { AlertService } from '@app/services';
import { Observable } from 'rxjs';

export type ExcelFileLoader<T> = (file: File) => Observable<T>;

@Component({
  selector: 'app-load-from-excel',
  templateUrl: './load-from-excel.component.html',
  styleUrls: ['./load-from-excel.component.scss']
})
export class LoadFromExcelComponent<T> {
  public file: File;
  public loading: boolean = false;

  constructor(
    @Inject(MAT_DIALOG_DATA) private readonly loader: ExcelFileLoader<T>,
    private readonly alert: AlertService,
    private readonly dialogRef: MatDialogRef<LoadFromExcelComponent<T>>
  ) {}

  public setFile(file: File): void {
    this.file = file;
  }

  public loadFile(): void {
    this.loading = true;
    this.loader(this.file).subscribe(
      templateTasks => {
        this.dialogRef.close(templateTasks);
      },
      () => {
        this.loading = false;
        this.clear();
        this.alert.error('Не удалось загрузить файл');
      }
    );
  }

  public clear(): void {
    this.file = undefined;
  }
}
