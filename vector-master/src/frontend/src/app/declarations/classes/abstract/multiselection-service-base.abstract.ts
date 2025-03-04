import { OnDestroy, Renderer2 } from '@angular/core';
import { EventUnlistener, MultiselectionContainerBlindSpots } from '@app/declarations';
import { isNullOrUndefined } from '@app/functions';
import { BehaviorSubject, combineLatest, Observable, of, Subject } from 'rxjs';
import { filter, shareReplay, switchMap, take } from 'rxjs/operators';

export abstract class MultiselectionServiceBase<RangeItemT> implements OnDestroy {
  private isSelectionModeActive: boolean = false;
  private readonly start$: BehaviorSubject<RangeItemT> = new BehaviorSubject(null);
  private readonly end$: BehaviorSubject<RangeItemT> = new BehaviorSubject(null);

  public readonly range$: Observable<RangeItemT[]> = combineLatest([this.start$, this.end$]).pipe(
    switchMap(([start, end]: [RangeItemT, RangeItemT]) => {
      if (isNullOrUndefined(start)) {
        return of([]);
      }
      if (isNullOrUndefined(end)) {
        return this.generateRange(start, start);
      }
      return this.generateRange(start, end);
    }),
    shareReplay(1)
  );

  private mouseDownUnlistener: EventUnlistener;
  private mouseMoveUnlistener: EventUnlistener;
  private clickUnlistener: EventUnlistener;
  private mouseUpUnlistener: EventUnlistener;

  public readonly multiselectorMousePosition$: Subject<[number, number]> = new Subject();
  public readonly selectionCompleted$: Subject<RangeItemT[]> = new Subject();

  constructor(protected readonly renderer: Renderer2, protected readonly document: Document) {}

  protected abstract generateRange(start: RangeItemT, end: RangeItemT): Observable<RangeItemT[]>;

  protected listenMouseDown(event: MouseEvent): void {
    if (this.isSelectionModeActive) {
      return;
    }

    this.isSelectionModeActive = true;
    this.multiselectorMousePosition$.next([event.clientX, event.clientY]);

    this.mouseMoveUnlistener = this.renderer.listen(this.document, 'mousemove', (moveEvent: MouseEvent) =>
      this.listenMouseMove(moveEvent)
    );

    this.clickUnlistener = this.renderer.listen(this.document, 'click', (clickEvent: MouseEvent) =>
      this.listenClick(clickEvent)
    );
    this.mouseUpUnlistener = this.renderer.listen(this.document, 'mouseup', (clickEvent: MouseEvent) =>
      this.listenClick(clickEvent)
    );
  }

  protected listenMouseMove(event: MouseEvent): void {
    if (Object.is(event.buttons, 0)) {
      this.completeMultiselection();
      return;
    }
    event.preventDefault();
    event.stopPropagation();
    this.multiselectorMousePosition$.next([event.clientX, event.clientY]);
  }

  protected listenClick(event: MouseEvent): void {
    event.preventDefault();
    event.stopPropagation();
    this.completeMultiselection();
  }

  public ngOnDestroy(): void {
    MultiselectionServiceBase.unlisten(this.mouseDownUnlistener);
    MultiselectionServiceBase.unlisten(this.mouseMoveUnlistener);
    MultiselectionServiceBase.unlisten(this.clickUnlistener);
    MultiselectionServiceBase.unlisten(this.mouseUpUnlistener);
  }

  public listenContainer(container: HTMLElement, blindSpots: MultiselectionContainerBlindSpots = null): void {
    if (isNullOrUndefined(blindSpots)) {
      blindSpots = {
        top: 0,
        right: 0,
        bottom: 0,
        left: 0
      };
    }
    this.mouseDownUnlistener = this.renderer.listen(container, 'mousedown', (event: MouseEvent) => {
      const containerClientRect: ClientRect = container.getBoundingClientRect();

      const containerMousePositionY: number = event.pageY - containerClientRect.top;
      const containerMousePositionX: number = event.pageX - containerClientRect.left;

      if (
        containerMousePositionY > blindSpots.top &&
        containerMousePositionY < containerClientRect.height - blindSpots.bottom &&
        containerMousePositionX > blindSpots.left &&
        containerMousePositionX < containerClientRect.width - blindSpots.right
      ) {
        this.listenMouseDown(event);
      }
    });
  }

  public select(rangeItem: RangeItemT): void {
    this.start$.pipe(take(1)).subscribe((start: RangeItemT) => {
      if (isNullOrUndefined(start)) {
        this.start$.next(rangeItem);
        return;
      }
      this.end$.next(rangeItem);
    });
  }

  public clearSelected(): void {
    this.start$.next(null);
    this.end$.next(null);
  }

  private completeMultiselection(): void {
    MultiselectionServiceBase.unlisten(this.mouseMoveUnlistener);
    MultiselectionServiceBase.unlisten(this.clickUnlistener);
    MultiselectionServiceBase.unlisten(this.mouseUpUnlistener);

    this.isSelectionModeActive = false;

    this.range$
      .pipe(
        take(1),
        filter((range: RangeItemT[]) => range.length > 0)
      )
      .subscribe((range: RangeItemT[]) => this.selectionCompleted$.next(range));
  }

  private static unlisten(unlistener: EventUnlistener): void {
    if (!isNullOrUndefined(unlistener)) {
      unlistener();
    }
  }
}
