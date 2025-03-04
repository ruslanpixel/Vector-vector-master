import { ChangeDetectionStrategy, Component, Input } from '@angular/core';
import { DocumentInfoModel } from '@app/declarations';
import { DocumentViewerService } from '@app/features/document-viewer/services/document-viewer.service';
import { DropdownItem } from '@meistersoft/pupakit';
import { Observable } from 'rxjs';

@Component({
  selector: 'app-document-viewer-selector-control',
  templateUrl: './document-viewer-selector-control.component.html',
  styleUrls: ['./document-viewer-selector-control.component.scss'],
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class DocumentViewerSelectorControlComponent {
  @Input() public documents: DocumentInfoModel[] = [];
  public currentId$: Observable<string> = this.documentViewerService.currentDocumentId$;

  constructor(private readonly documentViewerService: DocumentViewerService) {}

  public get options(): DropdownItem<string>[] {
    return this.documents.map((document: DocumentInfoModel) => ({ caption: document.name, data: document.id }));
  }

  public onFileInput(documentId: string): void {
    this.documentViewerService.currentDocumentId$.next(documentId);
  }
}
