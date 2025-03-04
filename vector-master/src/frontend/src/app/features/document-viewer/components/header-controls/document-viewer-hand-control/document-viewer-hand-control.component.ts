import { ChangeDetectionStrategy, Component } from '@angular/core';
import { DocumentViewerTools } from '@app/declarations/enums/document-viewer-tools.enum';
import { DocumentViewerService } from '@app/features/document-viewer/services/document-viewer.service';
import { Observable } from 'rxjs';
import { first, map } from 'rxjs/operators';

@Component({
  selector: 'app-document-viewer-hand-control',
  templateUrl: './document-viewer-hand-control.component.html',
  styleUrls: ['./document-viewer-hand-control.component.scss'],
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class DocumentViewerHandControlComponent {
  public readonly isVisible$: Observable<boolean> = this.documentViewerService.controlsAreVisible$;
  public readonly active$: Observable<boolean> = this.documentViewerService.activeTool$.pipe(
    map((tool: DocumentViewerTools) => tool === DocumentViewerTools.Hand)
  );

  constructor(private readonly documentViewerService: DocumentViewerService) {}

  public enabled(event: MouseEvent): void {
    event.stopPropagation();
    this.active$.pipe(first()).subscribe((isActive: boolean) => {
      this.documentViewerService.activeTool$.next(!isActive ? DocumentViewerTools.Hand : null);
    });
  }
}
