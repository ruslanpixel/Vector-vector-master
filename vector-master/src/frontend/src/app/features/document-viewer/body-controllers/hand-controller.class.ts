import { DocumentViewerTools } from '@app/declarations/enums/document-viewer-tools.enum';
import { BodyController } from '@app/declarations/interfaces/body-controller.interface';
import { Margin } from '@app/declarations/interfaces/margin.interface';
import { Point } from '@app/declarations/interfaces/point.interface';
import { EventUnlistener } from '@app/declarations/types/event-unlistener.type';
import { filterNotNil, isNullOrUndefined } from '@app/functions';
import { BehaviorSubject, Subscription } from 'rxjs';
import { filter, first, map, withLatestFrom } from 'rxjs/operators';

import { DocumentViewerService } from '../services/document-viewer.service';

export class HandController implements BodyController {
  public readonly mousePosition: Point = { x: 0, y: 0 };

  public readonly deltaXPx$: BehaviorSubject<number> = new BehaviorSubject<number>(0);
  public readonly deltaYPx$: BehaviorSubject<number> = new BehaviorSubject<number>(0);

  private readonly subscription: Subscription = new Subscription();
  private moveToolHand: boolean = false;
  private mouseDownUnlistener: EventUnlistener;
  private mouseMoveUnlistener: EventUnlistener;
  private mouseUpUnlistener: EventUnlistener;

  constructor(private readonly documentViewerService: DocumentViewerService) {}
  public init(): void {
    this.subscription
      .add(this.handleDeltaXPxChanges())
      .add(this.handleDeltaYPxChanges())
      .add(this.handleActiveToolChanges());
    this.mouseDownUnlistener = this.documentViewerService.renderer.listen(
      this.documentViewerService.documentWrapper.nativeElement,
      'mousedown',
      this.processMouseDown
    );
  }

  public destroy(): void {
    this.subscription.unsubscribe();

    if (!isNullOrUndefined(this.mouseDownUnlistener)) {
      this.mouseDownUnlistener();
    }
  }

  public handleDeltaXPxChanges(): Subscription {
    return this.deltaXPx$
      .pipe(
        filterNotNil(),
        withLatestFrom(this.documentViewerService.activeTool$),
        filter(
          ([delta, activeTool]: [number, DocumentViewerTools]) => delta !== 0 && activeTool === DocumentViewerTools.Hand
        ),
        map(([delta]: [number, DocumentViewerTools]) => delta)
      )
      .subscribe((delta: number) => {
        this.onMoveX(delta);
      });
  }

  public handleDeltaYPxChanges(): Subscription {
    return this.deltaYPx$
      .pipe(
        filterNotNil(),
        withLatestFrom(this.documentViewerService.activeTool$),
        filter(
          ([delta, activeTool]: [number, DocumentViewerTools]) => delta !== 0 && activeTool === DocumentViewerTools.Hand
        ),
        map(([delta]: [number, DocumentViewerTools]) => delta)
      )
      .subscribe((delta: number) => {
        this.onMoveY(delta);
      });
  }

  public handleActiveToolChanges(): Subscription {
    return this.documentViewerService.activeTool$.subscribe((activeTool: DocumentViewerTools) => {
      if (activeTool === DocumentViewerTools.Hand) {
        this.setCursor('grab');
        return;
      }

      this.setCursor('default');
    });
  }

  public processMouseDown: (event: MouseEvent) => void = (event: MouseEvent) => {
    event.stopPropagation();
    this.documentViewerService.activeTool$.pipe(first()).subscribe((tool: DocumentViewerTools) => {
      if (tool !== DocumentViewerTools.Hand) {
        return;
      }
      this.moveToolHand = true;
      this.mousePosition.x = event.pageX;
      this.mousePosition.y = event.pageY;

      this.mouseMoveUnlistener = this.documentViewerService.renderer.listen(
        this.documentViewerService.documentWrapper.nativeElement,
        'mousemove',
        this.onMouseMove
      );

      this.mouseUpUnlistener = this.documentViewerService.renderer.listen(
        this.documentViewerService.document,
        'mouseup',
        this.onMouseUp
      );
    });
  };

  public readonly onMouseMove = (event: MouseEvent): void => {
    event.stopPropagation();
    if (this.moveToolHand) {
      this.deltaXPx$.next(this.mousePosition.x - event.pageX);
      this.deltaYPx$.next(this.mousePosition.y - event.pageY);
      this.mousePosition.x = event.pageX;
      this.mousePosition.y = event.pageY;
    }
  };

  public readonly onMouseUp = (event: MouseEvent): void => {
    event.stopPropagation();
    if (this.moveToolHand) {
      this.moveToolHand = false;
    }
    this.mouseMoveUnlistener();
    this.mouseUpUnlistener();
  };

  private onMoveX(delta: number): void {
    this.documentViewerService.documentMargin$.pipe(first()).subscribe((documentMargin: Margin) => {
      if (documentMargin.horisontal > 0) {
        return;
      }
      this.documentViewerService.documentWrapper.nativeElement.scrollLeft =
        this.documentViewerService.documentWrapper.nativeElement.scrollLeft + delta;
    });
  }

  private onMoveY(delta: number): void {
    this.documentViewerService.documentMargin$.pipe(first()).subscribe((documentMargin: Margin) => {
      if (documentMargin.vertical > 0) {
        return;
      }
      this.documentViewerService.documentWrapper.nativeElement.scrollTop =
        this.documentViewerService.documentWrapper.nativeElement.scrollTop + delta;
    });
  }

  private setCursor(cursor: 'default' | 'grab'): void {
    this.documentViewerService.documentWrapper.nativeElement.style.cursor = cursor;
  }
}
