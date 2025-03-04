import { ChangeDetectionStrategy, Component, Inject } from '@angular/core';
import { MAT_DIALOG_DATA, MatDialogRef } from '@angular/material/dialog';
import { AlertService } from '@app/services';
import { Observable } from 'rxjs';

@Component({
  selector: 'app-edit-image-dialog',
  templateUrl: './edit-image-dialog.component.html',
  styleUrls: ['./edit-image-dialog.component.scss'],
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class EditImageDialogComponent {
  public uploadingStatus: boolean = false;

  constructor(
    @Inject(MAT_DIALOG_DATA) public readonly uploaderImageCallback: (file: File) => Observable<void>,
    private readonly dialogRef: MatDialogRef<EditImageDialogComponent>,
    private readonly alert: AlertService
  ) {}

  public onUploadedHandler(): void {
    this.dialogRef.close(true);
  }

  public onUploadingHandler(): void {
    this.uploadingStatus = true;
  }

  public onErrorHandler(message: string): void {
    this.uploadingStatus = false;
    this.alert.error(message);
  }

  public close(): void {
    this.dialogRef.close(null);
  }
}
