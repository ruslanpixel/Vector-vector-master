import { AfterViewInit, ChangeDetectionStrategy, Component, HostBinding, Input } from '@angular/core';

import { DocumentViewerService } from '../../services/document-viewer.service';

@Component({
  selector: 'app-document-viewer-header',
  templateUrl: './document-viewer-header.component.html',
  styleUrls: ['./document-viewer-header.component.scss'],
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class DocumentViewerHeaderComponent implements AfterViewInit {
  @Input() @HostBinding('class.is-full-screen') public isFullScreen: boolean = true;
  constructor(private readonly documentViewerService: DocumentViewerService) {}

  public ngAfterViewInit(): void {
    this.documentViewerService.headerControlsIsReady$.next(true);
  }
}
