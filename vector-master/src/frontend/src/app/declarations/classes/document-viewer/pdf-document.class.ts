import { ONE_PERCENT_WHOLE } from '@app/constants/one-percent-whole.const';
import { ViewableDocument } from '@app/declarations/interfaces/viewable-document.interface';
import { isNullOrUndefined, mapToVoid } from '@app/functions';
import {
  getDocument,
  PDFDocumentProxy,
  PDFLoadingTask,
  PDFPageProxy,
  PDFPageViewport,
  PDFPromise,
  PDFRenderTask
} from 'pdfjs-dist';
import { Observable, Subscriber } from 'rxjs';
import { switchMap } from 'rxjs/operators';

import { ViewableDocumentBase } from '../abstract/viewable-document-base.abstract';

export class PdfDocument extends ViewableDocumentBase {
  private isLoaded: boolean = false;

  public render(canvas: HTMLCanvasElement): Observable<ViewableDocument> {
    if (isNullOrUndefined(this.pageNumber)) {
      this.pageNumber = 1;
    }
    const url: string = URL.createObjectURL(this.content);
    return this.getDocument(url).pipe(
      switchMap((pdf: PDFDocumentProxy) => {
        return this.getPage(pdf).pipe(switchMap(page => this.getRenderTask(page, pdf, canvas)));
      })
    );
  }

  public resize(canvas: HTMLCanvasElement): Observable<void> {
    return this.render(canvas).pipe(mapToVoid());
  }

  private getDocument(url: string): Observable<PDFDocumentProxy> {
    return new Observable<PDFDocumentProxy>((subscriber: Subscriber<PDFDocumentProxy>): void => {
      const loadingTask: PDFLoadingTask<PDFDocumentProxy> = getDocument(url);
      loadingTask.promise.then((page: PDFDocumentProxy) => {
        subscriber.next(page);
        subscriber.complete();
      });
    });
  }

  private getPage(pdf: PDFDocumentProxy): Observable<PDFPageProxy> {
    return new Observable<PDFPageProxy>((subscriber: Subscriber<PDFPageProxy>): void => {
      const loadingPageTask: PDFPromise<PDFPageProxy> = pdf.getPage(this.pageNumber);
      loadingPageTask.then((page: PDFPageProxy) => {
        subscriber.next(page);
        subscriber.complete();
      });
    });
  }

  private getRenderTask(
    page: PDFPageProxy,
    pdf: PDFDocumentProxy,
    canvas: HTMLCanvasElement
  ): Observable<ViewableDocument> {
    return new Observable<ViewableDocument>((subscriber: Subscriber<ViewableDocument>): void => {
      const coefficient: number = this.scale * ONE_PERCENT_WHOLE;
      const viewport: PDFPageViewport = page.getViewport({ scale: coefficient });

      this.currentSize = {
        width: viewport.width,
        height: viewport.height
      };

      canvas.width = this.currentSize.width;
      canvas.height = this.currentSize.height;

      if (!this.isLoaded) {
        this.pageCount = pdf.numPages;
      }

      this.defaultSize = {
        width: (this.defaultScale * this.currentSize.width) / this.scale,
        height: (this.defaultScale * this.currentSize.height) / this.scale
      };
      this.optimalScale = this.getOptimalScalePercentage(this.defaultSize);

      const canvasContext: CanvasRenderingContext2D = canvas.getContext('2d');
      const renderTask: PDFRenderTask = page.render({ canvasContext, viewport });

      renderTask.promise.then(() => {
        this.isLoaded = true;

        subscriber.next(this);
        subscriber.complete();
      });
    });
  }
}
