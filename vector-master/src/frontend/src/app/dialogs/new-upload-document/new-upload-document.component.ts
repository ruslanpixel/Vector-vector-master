import { Component, ViewChild } from '@angular/core';
import { MatDialogRef } from '@angular/material/dialog';
import { DocumentsUploaderComponent } from '@app/shared/components/documents-uploader/documents-uploader.component';

@Component({
  selector: 'app-new-upload-document',
  templateUrl: './new-upload-document.component.html',
  styleUrls: ['./new-upload-document.component.scss']
})
export class NewUploadDocumentComponent {
  @ViewChild(DocumentsUploaderComponent)
  private readonly uploaderComponent: DocumentsUploaderComponent;

  constructor(private readonly dialogRef: MatDialogRef<NewUploadDocumentComponent>) {}

  public closeWithUploadedData(): void {
    this.dialogRef.close(this.uploaderComponent.uploadedDocuments);
  }

  public closeWithoutUploadedData(): void {
    this.uploaderComponent.clear();
    this.dialogRef.close([]);
  }
}
