import { VOID } from '@app/constants/void.const';
import { Size } from '@app/declarations/interfaces/size.interface';
import { ViewableDocument } from '@app/declarations/interfaces/viewable-document.interface';
import { Observable, of, Subscriber } from 'rxjs';

import { ViewableDocumentBase } from '../abstract/viewable-document-base.abstract';

export class ImageDocument extends ViewableDocumentBase {
  private image: HTMLImageElement;

  public render(canvas: HTMLCanvasElement): Observable<ViewableDocument> {
    return new Observable<ViewableDocument>((subscriber: Subscriber<ViewableDocument>): void => {
      const url: string = URL.createObjectURL(this.content);
      this.image = new Image();
      this.image.src = url;
      this.image.onload = this.getImageOnloadHandler(canvas, subscriber);
    });
  }

  public resize(): Observable<void> {
    return of(VOID);
  }

  private getImageOnloadHandler(canvas: HTMLCanvasElement, subscriber: Subscriber<ViewableDocument>): () => void {
    return (): void => {
      const canvasSize: Size = {
        width: this.image.width,
        height: this.image.height
      };

      canvas.width = canvasSize.width;
      canvas.height = canvasSize.height;

      const context: CanvasRenderingContext2D = canvas.getContext('2d');
      context.drawImage(this.image, 0, 0, canvasSize.width, canvasSize.height);

      this.currentSize = canvasSize;
      this.defaultSize = canvasSize;
      this.optimalScale = this.getOptimalScalePercentage(this.defaultSize);
      subscriber.next(this);
      subscriber.complete();
    };
  }
}
