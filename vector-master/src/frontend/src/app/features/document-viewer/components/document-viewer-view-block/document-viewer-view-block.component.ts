import {
  AfterViewInit,
  ChangeDetectionStrategy,
  Component,
  ElementRef,
  OnDestroy,
  Renderer2,
  ViewChild
} from '@angular/core';
import { ViewableDocument } from '@app/declarations';
import { Size } from '@app/declarations/interfaces/size.interface';
import { filterNotNil } from '@app/functions';
import { Subscription } from 'rxjs';
import { debounceTime, switchMap, tap, withLatestFrom } from 'rxjs/operators';

import { DocumentViewerService } from '../../services/document-viewer.service';

@Component({
  selector: 'app-document-viewer-view-block',
  templateUrl: './document-viewer-view-block.component.html',
  styleUrls: ['./document-viewer-view-block.component.scss'],
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class DocumentViewerViewBlockComponent implements AfterViewInit, OnDestroy {
  @ViewChild('canvasDocument', { static: true })
  private readonly canvasDocument: ElementRef<HTMLCanvasElement>;

  private readonly subscription: Subscription = new Subscription();

  constructor(private readonly documentViewerService: DocumentViewerService, private readonly renderer: Renderer2) {}

  public ngAfterViewInit(): void {
    this.subscription.add(this.handleDocumentChanges());
    this.subscription.add(this.handleDocumetSizeChanges());
    this.subscription.add(this.handleScaleChanges());
    this.subscription.add(this.handlePageNumberChanges());
  }

  public ngOnDestroy(): void {
    this.subscription.unsubscribe();
  }

  public handleDocumentChanges(): Subscription {
    return this.documentViewerService.currentDocument$
      .pipe(
        filterNotNil(),
        withLatestFrom(this.documentViewerService.scale$, this.documentViewerService.documentViewSize$),
        switchMap(([currentDocument, scale, documentViewSize]: [ViewableDocument, number, Size]) => {
          currentDocument.scale = scale;
          currentDocument.documentViewSize = documentViewSize;
          return currentDocument.render(this.canvasDocument.nativeElement);
        })
      )
      .subscribe((document: ViewableDocument) => {
        this.documentViewerService.documentSize$.next(document.defaultSize);
        this.documentViewerService.pageCount$.next(document.pageCount);
        if (document.optimalScale !== this.documentViewerService.defaultScale) {
          this.documentViewerService.scale$.next(document.optimalScale);
        }
        this.documentViewerService.isLoading$.next(false);
      });
  }

  public handleDocumetSizeChanges(): Subscription {
    return this.documentViewerService.documentSize$.pipe(filterNotNil()).subscribe((documentSize: Size) => {
      this.renderer.setStyle(this.canvasDocument.nativeElement, 'width', `${documentSize.width}px`);
      this.renderer.setStyle(this.canvasDocument.nativeElement, 'height', `${documentSize.height}px`);
    });
  }

  public handleScaleChanges(): Subscription {
    return this.documentViewerService.scale$
      .pipe(
        debounceTime(200),
        withLatestFrom(this.documentViewerService.currentDocument$.pipe(filterNotNil())),
        switchMap(([scale, currentDocument]: [number, ViewableDocument]) => {
          currentDocument.scale = scale;
          return currentDocument.resize(this.canvasDocument.nativeElement);
        })
      )
      .subscribe();
  }

  public handlePageNumberChanges(): Subscription {
    return this.documentViewerService.pageNumber$
      .pipe(
        debounceTime(200),
        tap(() => this.documentViewerService.documentIsHidden$.next(true)),
        withLatestFrom(this.documentViewerService.currentDocument$),
        switchMap(([pageNumber, currentDocument]: [number, ViewableDocument]) => {
          currentDocument.pageNumber = pageNumber;
          return currentDocument.render(this.canvasDocument.nativeElement);
        })
      )
      .subscribe((document: ViewableDocument) => {
        this.documentViewerService.documentSize$.next(document.currentSize);
        this.documentViewerService.documentIsHidden$.next(false);
      });
  }
}
