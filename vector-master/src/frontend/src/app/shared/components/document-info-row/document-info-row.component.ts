import { ChangeDetectionStrategy, Component, Input } from '@angular/core';
import { DocumentInfoModel } from '@app/declarations';
import { isDocumentSupported } from '@app/functions';

@Component({
  selector: 'app-document-info-row',
  templateUrl: './document-info-row.component.html',
  styleUrls: ['./document-info-row.component.scss'],
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class DocumentInfoRowComponent {
  @Input()
  public document: DocumentInfoModel;

  public canOpenDocument(document: DocumentInfoModel): boolean {
    return isDocumentSupported(document.name);
  }
}
