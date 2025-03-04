import { ONE_PERCENT_WHOLE } from '@app/constants/one-percent-whole.const';
import { BodyController, DocumentViewerTools, Size, ViewableDocument } from '@app/declarations';
import { EventUnlistener } from '@app/declarations/types/event-unlistener.type';
import { filterNotNil, isNullOrUndefined } from '@app/functions';
import { combineLatest, Subscription } from 'rxjs';
import { filter, first, map, withLatestFrom } from 'rxjs/operators';

import { DocumentViewerService } from '../services/document-viewer.service';

export class ScaleController implements BodyController {
  private readonly subscription: Subscription = new Subscription();
  private mouseWheelUnlistener: EventUnlistener;

  constructor(private readonly documentViewerService: DocumentViewerService) {}

  public init(): void {
    this.subscription.add(
      this.documentViewerService.scale$
        .pipe(filterNotNil(), withLatestFrom(this.documentViewerService.currentDocument$))
        .subscribe(([scale, currentDocument]: [number, ViewableDocument]) => {
          this.resize(currentDocument.defaultSize, scale);
        })
    );

    this.mouseWheelUnlistener = this.documentViewerService.renderer.listen(
      this.documentViewerService.documentWrapper.nativeElement,
      'mousewheel',
      (event: WheelEvent) => this.processMouseWheel(event)
    );
  }

  public destroy(): void {
    this.subscription.unsubscribe();

    if (!isNullOrUndefined(this.mouseWheelUnlistener)) {
      this.mouseWheelUnlistener();
    }
  }

  private resize(documentDefaultSize: Size, scale: number): void {
    const documentWrapperElement: HTMLElement = this.documentViewerService.documentWrapper.nativeElement;
    const canvasWrapperElement: HTMLElement = this.documentViewerService.canvasWrapper.nativeElement;

    const centerTop: number = documentWrapperElement.clientHeight / 2;
    const centerLeft: number = documentWrapperElement.clientWidth / 2;
    const indentedTop: number = canvasWrapperElement.clientHeight * ONE_PERCENT_WHOLE;
    const indentedLeft: number = canvasWrapperElement.clientWidth * ONE_PERCENT_WHOLE;

    const topOffsetPercents: number = (centerTop + documentWrapperElement.scrollTop) / indentedTop;
    const leftOffsetPercents: number = (centerLeft + documentWrapperElement.scrollLeft) / indentedLeft;

    const newSize: Size = {
      width: Math.ceil(documentDefaultSize.width * scale * ONE_PERCENT_WHOLE),
      height: Math.ceil(documentDefaultSize.height * scale * ONE_PERCENT_WHOLE)
    };

    this.documentViewerService.documentSize$.next(newSize);

    const scrollTop: number = canvasWrapperElement.clientHeight * ONE_PERCENT_WHOLE * topOffsetPercents - centerTop;
    const scrollLeft: number = canvasWrapperElement.clientWidth * ONE_PERCENT_WHOLE * leftOffsetPercents - centerLeft;

    this.documentViewerService.documentWrapper.nativeElement.scrollTop = scrollTop;
    this.documentViewerService.documentWrapper.nativeElement.scrollLeft = scrollLeft;
  }

  private processMouseWheel(event: WheelEvent): void {
    event.preventDefault();
    event.stopPropagation();
    combineLatest([this.documentViewerService.scale$, this.documentViewerService.activeTool$])
      .pipe(
        first(),
        filter(([_, tool]: [number, DocumentViewerTools]) => tool === DocumentViewerTools.Hand),
        map(([scale]: [number, DocumentViewerTools]) => {
          const delta: number = -event.deltaY * 0.03;
          return this.documentViewerService.getNewScale(scale + delta);
        })
      )
      .subscribe((newScale: number) => this.documentViewerService.scale$.next(newScale));
  }
}
