import { DOCUMENT } from '@angular/common';
import { ElementRef, Inject, Injectable, Renderer2 } from '@angular/core';
import { PdfDocument } from '@app/declarations/classes/document-viewer';
import { DocumentViewerTools } from '@app/declarations/enums/document-viewer-tools.enum';
import { FileExtension } from '@app/declarations/enums/file-extension.enum';
import { BodyController } from '@app/declarations/interfaces/body-controller.interface';
import { Margin } from '@app/declarations/interfaces/margin.interface';
import { Size } from '@app/declarations/interfaces/size.interface';
import { ViewableDocument } from '@app/declarations/interfaces/viewable-document.interface';
import { filterNotNil, getFileExtensionByContentType, isNullOrUndefined } from '@app/functions';
import { DocumentsRequestsService } from '@app/services';
import { BehaviorSubject, combineLatest, Observable, Subject } from 'rxjs';
import { distinctUntilChanged, map, shareReplay, switchMap, tap } from 'rxjs/operators';

@Injectable({
  providedIn: 'root'
})
export class DocumentViewerService {
  public readonly defaultScale: number = 100;
  public readonly minScale: number = 1;
  public readonly maxScale: number = 500;

  public readonly isLoading$: BehaviorSubject<boolean> = new BehaviorSubject<boolean>(true);

  public readonly documentIsHidden$: BehaviorSubject<boolean> = new BehaviorSubject<boolean>(false);

  public readonly currentDocumentId$: BehaviorSubject<string> = new BehaviorSubject<string>(null);
  public readonly currentDocument$: Observable<ViewableDocument> = this.currentDocumentId$.pipe(
    filterNotNil(),
    distinctUntilChanged(),
    tap(() => this.isLoading$.next(true)),
    switchMap((documentId: string) => this.getFile(documentId)),
    map((content: Blob) => {
      this.setViewSize();

      const extention: FileExtension = getFileExtensionByContentType(content.type);
      const viewableDocument: Partial<ViewableDocument> = { defaultScale: this.defaultScale, content, extention };

      return new PdfDocument(viewableDocument);
    }),
    shareReplay(1)
  );

  public readonly scale$: BehaviorSubject<number> = new BehaviorSubject<number>(this.defaultScale);
  public readonly pageNumber$: Subject<number> = new Subject<number>();
  public readonly pageCount$: BehaviorSubject<number> = new BehaviorSubject<number>(1);
  public readonly documentSize$: BehaviorSubject<Size> = new BehaviorSubject<Size>(null);
  public readonly documentViewSize$: BehaviorSubject<Size> = new BehaviorSubject<Size>(null);
  public readonly documentMargin$: BehaviorSubject<Margin> = new BehaviorSubject<Margin>({
    horisontal: 0,
    vertical: 0
  });

  public readonly activeTool$: BehaviorSubject<DocumentViewerTools> = new BehaviorSubject<DocumentViewerTools>(null);

  public readonly documentIsSelected$: Observable<boolean> = this.currentDocumentId$.pipe(
    map(currentDocumentId => !isNullOrUndefined(currentDocumentId))
  );

  public readonly documentIsUnknown$: Observable<boolean> = this.currentDocument$.pipe(
    map((currentDocument: ViewableDocument) => {
      if (isNullOrUndefined(currentDocument)) {
        this.isLoading$.next(false);
        return true;
      }

      return false;
    })
  );

  public readonly controlsAreVisible$: Observable<boolean> = combineLatest([
    this.documentIsSelected$,
    this.isLoading$,
    this.documentIsUnknown$
  ]).pipe(
    map(([documentIsSelected, isLoading, documentIsUnknown]: [boolean, boolean, boolean]) => {
      return documentIsSelected && !isLoading && !documentIsUnknown;
    })
  );

  public readonly headerControlsIsReady$: BehaviorSubject<boolean> = new BehaviorSubject<boolean>(false);

  public bodyControllers: BodyController[] = [];

  public get documentWrapper(): ElementRef<HTMLElement> {
    return this.documentWrapperRef;
  }

  public set documentWrapper(documentWrapper: ElementRef<HTMLElement>) {
    if (isNullOrUndefined(this.documentWrapperRef)) {
      this.documentWrapperRef = documentWrapper;
    }
  }

  public get canvasWrapper(): ElementRef<HTMLElement> {
    return this.canvasWrapperRef;
  }

  public set canvasWrapper(canvasWrapper: ElementRef<HTMLElement>) {
    if (isNullOrUndefined(this.canvasWrapperRef)) {
      this.canvasWrapperRef = canvasWrapper;
    }
  }

  public get renderer(): Renderer2 {
    return this.bodyRenderer;
  }

  public set renderer(renderer: Renderer2) {
    if (isNullOrUndefined(this.bodyRenderer)) {
      this.bodyRenderer = renderer;
    }
  }

  private documentWrapperRef: ElementRef<HTMLElement>;
  private canvasWrapperRef: ElementRef<HTMLElement>;
  private bodyRenderer: Renderer2;

  constructor(
    @Inject(DOCUMENT) public readonly document: Document,
    private readonly documentsRequestsService: DocumentsRequestsService
  ) {}

  public setViewSize(): void {
    const documentViewSize: Size = {
      width: this.documentWrapper.nativeElement.clientWidth,
      height: this.documentWrapper.nativeElement.clientHeight
    };
    this.documentViewSize$.next(documentViewSize);
  }

  public getNewScale(scale: number): number {
    if (scale < this.minScale) {
      return this.minScale;
    }
    if (scale > this.maxScale) {
      return this.maxScale;
    }
    return scale;
  }

  public clearContainers(): void {
    this.documentWrapperRef = undefined;
    this.canvasWrapperRef = undefined;
    this.bodyRenderer = undefined;
  }

  private getFile(documentId: string): Observable<Blob> {
    return this.documentsRequestsService.getBlobFile(documentId);
  }
}
