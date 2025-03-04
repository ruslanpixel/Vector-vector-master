import { FileExtension } from '@app/declarations/enums/file-extension.enum';
import { Size } from '@app/declarations/interfaces/size.interface';
import { ViewableDocument } from '@app/declarations/interfaces/viewable-document.interface';
import { Observable } from 'rxjs';

export abstract class ViewableDocumentBase implements ViewableDocument {
  public extention: FileExtension;
  public content: Blob;
  public defaultScale: number;
  public optimalScale: number;
  public scale: number;
  public pageNumber: number;
  public pageCount: number;
  public documentViewSize: Size;
  public defaultSize: Size;
  public currentSize: Size;

  private readonly viewPaddingWidthPx: number = 18;

  constructor(viewableDocument: Partial<ViewableDocument>) {
    Object.assign(this, viewableDocument);
  }

  protected getOptimalScalePercentage(documentSize: Size): number {
    const canvasSize: Size = this.getCanvasSize(documentSize);
    return Math.floor((canvasSize.width * 100) / documentSize.width);
  }

  public abstract render(canvas: HTMLCanvasElement): Observable<ViewableDocument>;
  public abstract resize(canvas: HTMLCanvasElement): Observable<void>;

  private getCanvasSize(documentSize: Size): Size {
    const documentWithPaddingSize: Size = {
      width: documentSize.width + this.viewPaddingWidthPx,
      height: documentSize.height + this.viewPaddingWidthPx
    };

    if (
      documentWithPaddingSize.width <= this.documentViewSize.width &&
      documentWithPaddingSize.height <= this.documentViewSize.height
    ) {
      return documentSize;
    }

    const documentViewAspectRatio: number = this.documentViewSize.width / this.documentViewSize.height;
    const documentAspectRatio: number = documentSize.width / documentSize.height;

    if (documentAspectRatio > documentViewAspectRatio) {
      return this.getCanvasSizeByDocumentViewWidth(documentAspectRatio);
    }

    return this.getCanvasSizeByDocumentViewHeight(documentAspectRatio);
  }

  private getCanvasSizeByDocumentViewWidth(documentAspectRatio: number): Size {
    const width: number = this.documentViewSize.width - this.viewPaddingWidthPx;
    return {
      width,
      height: width / documentAspectRatio - this.viewPaddingWidthPx
    };
  }

  private getCanvasSizeByDocumentViewHeight(documentAspectRatio: number): Size {
    const height: number = this.documentViewSize.height - this.viewPaddingWidthPx;
    return {
      width: height * documentAspectRatio - this.viewPaddingWidthPx,
      height
    };
  }
}
