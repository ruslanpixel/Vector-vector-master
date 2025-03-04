import { ChangeDetectionStrategy, Component } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { Observable } from 'rxjs';
import { first, map, shareReplay } from 'rxjs/operators';

@Component({
  selector: 'app-documents-viewer-page',
  templateUrl: './documents-viewer-page.component.html',
  styleUrls: ['./documents-viewer-page.component.scss'],
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class DocumentViewerPageComponent {
  public readonly selectedFileId$: Observable<string> = this.activatedRoute.paramMap.pipe(
    first(),
    map(params => params.get('id')),
    shareReplay(1)
  );

  constructor(private readonly activatedRoute: ActivatedRoute) {}
}
