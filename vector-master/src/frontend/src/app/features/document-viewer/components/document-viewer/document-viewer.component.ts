import { ChangeDetectionStrategy, Component, Input, OnChanges, OnDestroy } from '@angular/core';
import { isNullOrUndefined } from '@app/functions';

import { DocumentViewerService } from '../../services/document-viewer.service';

@Component({
  selector: 'app-document-viewer',
  templateUrl: './document-viewer.component.html',
  styleUrls: ['./document-viewer.component.scss'],
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class DocumentViewerComponent implements OnChanges, OnDestroy {
  @Input() public documentId: string;

  constructor(private readonly documentViewerService: DocumentViewerService) {}

  public ngOnChanges(): void {
    if (!isNullOrUndefined(this.documentId)) {
      this.documentViewerService.currentDocumentId$.next(this.documentId);
    }
  }

  public ngOnDestroy(): void {
    this.documentViewerService.clearContainers();
    this.documentViewerService.currentDocumentId$.next(null);
    this.documentViewerService.headerControlsIsReady$.next(false);
  }
}
