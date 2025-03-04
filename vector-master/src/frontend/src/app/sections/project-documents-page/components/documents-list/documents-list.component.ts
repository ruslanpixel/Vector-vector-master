import { ChangeDetectionStrategy, Component, EventEmitter, Input, Output } from '@angular/core';
import { DocumentInfoModel } from '@app/declarations';
import { DocumentWithRelationModel } from '@app/declarations/models/document-with-relation.model';
import { generateRange } from '@app/functions';
import { isDocumentSupported } from '@app/functions/is-document-supported.function';

@Component({
  selector: 'app-documents-list',
  templateUrl: './documents-list.component.html',
  styleUrls: ['./documents-list.component.scss'],
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class DocumentsListComponent {
  @Input() public documentsList: DocumentWithRelationModel[] = [];
  @Input() public loading: boolean = false;
  @Input() public loadingListItemsCount: number;

  @Output() public deleteDocument: EventEmitter<string> = new EventEmitter<string>();

  public range: (x: number) => number[] = generateRange;

  public canOpenDocument(document: DocumentInfoModel): boolean {
    return isDocumentSupported(document.name);
  }

  public delete(documentId: string): void {
    this.deleteDocument.emit(documentId);
  }
}
