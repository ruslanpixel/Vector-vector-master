import { HttpResponse } from '@angular/common/http';
import { Component, Inject, OnInit, ViewChild } from '@angular/core';
import { MAT_DIALOG_DATA, MatDialogRef } from '@angular/material/dialog';
import { MatSelectionList } from '@angular/material/list';
import { paginationHackParams } from '@app/constants/pagination-hack';
import { DocumentInfoModel } from '@app/declarations';
import { ProjectsRequestsService } from '@app/services';
import { DocumentsUploaderComponent } from '@app/shared/components';
import { Observable } from 'rxjs';
import { map } from 'rxjs/operators';

interface AttachDocumentsInitialData {
  projectId: string;
  selectedDocuments: DocumentInfoModel[];
}

@Component({
  selector: 'app-attach-document',
  templateUrl: './attach-document.component.html',
  styleUrls: ['./attach-document.component.scss']
})
export class AttachDocumentComponent implements OnInit {
  @ViewChild(DocumentsUploaderComponent)
  private readonly uploaderComponent: DocumentsUploaderComponent;

  @ViewChild(MatSelectionList)
  private readonly selection: MatSelectionList;

  public documents$: Observable<DocumentInfoModel[]>;
  public formValid: boolean = false;
  public isFormLoading: boolean = true;
  private static readonly defaultInitialData: AttachDocumentsInitialData = {
    projectId: null,
    selectedDocuments: []
  };

  constructor(
    @Inject(MAT_DIALOG_DATA)
    private readonly initialData: AttachDocumentsInitialData = AttachDocumentComponent.defaultInitialData,
    private readonly dialogReference: MatDialogRef<AttachDocumentComponent>,
    private readonly projectRequestsService: ProjectsRequestsService
  ) {}

  public ngOnInit(): void {
    this.documents$ = this.projectRequestsService
      .getAllDocuments(this.initialData.projectId, paginationHackParams)
      .pipe(map((response: HttpResponse<DocumentInfoModel[]>) => response.body));

    this.documents$.subscribe(() => (this.isFormLoading = false));
  }

  public updateFormValidationStatus(): void {
    const hasSelector: boolean = this.selection !== undefined;
    const selectorHasValue: boolean = !this.selection.selectedOptions.isEmpty();
    const uploaderHasCorrectValues: boolean = this.uploaderComponent.hasValidValues;
    const uploaderInUploadingState: boolean = this.uploaderComponent.isSomeFilesNotUploaded;

    this.formValid = hasSelector && !uploaderInUploadingState && (selectorHasValue || uploaderHasCorrectValues);
  }

  public documentWasSelected(documentId: string): boolean {
    return this.initialData.selectedDocuments.some(x => x.id === documentId);
  }

  public closeWithData(): void {
    this.dialogReference.close([
      ...this.selection.selectedOptions.selected.map(item => item.value),
      ...this.uploaderComponent.uploadedDocuments
    ]);
  }

  public closeWithoutData(): void {
    this.uploaderComponent.clear();
    this.dialogReference.close([]);
  }
}
