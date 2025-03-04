import { AfterViewInit, Directive, ElementRef, Input, OnDestroy, OnInit, Renderer2 } from '@angular/core';
import { MatTooltip } from '@angular/material/tooltip';
import { EventUnlistener } from '@app/declarations';
import { Observable, Subscription, timer } from 'rxjs';
import { mapTo, publish, refCount } from 'rxjs/operators';

@Directive({
  selector: '[appTextOverflow]',
  providers: [MatTooltip]
})
export class TextOverflowDirective implements AfterViewInit, OnInit, OnDestroy {
  @Input()
  public linesCount: number = 1;

  private subscription: Subscription;
  private tooltipAssigned: boolean;
  private unlisteners: EventUnlistener[] = [];
  private static readonly overflowCheckTimer: Observable<void> = timer(0, 1000).pipe(
    mapTo(void 0),
    publish(),
    refCount()
  );

  constructor(
    private readonly tooltip: MatTooltip,
    private readonly elementRef: ElementRef<HTMLElement>,
    private readonly renderer: Renderer2
  ) {}

  public ngAfterViewInit(): void {
    this.subscription = TextOverflowDirective.overflowCheckTimer.subscribe(() => {
      const element: HTMLElement = this.elementRef.nativeElement;
      const mustBeAssigned: boolean =
        element.offsetWidth < element.scrollWidth || element.offsetHeight < element.scrollHeight;

      const assignationChanged: boolean = this.tooltipAssigned !== mustBeAssigned;
      if (!assignationChanged) {
        return;
      }

      if (mustBeAssigned) {
        this.tooltip.message = this.elementRef.nativeElement.innerText;
        this.tooltip.tooltipClass = 'ellipsis-text-tooltip';
        this.tooltipAssigned = true;
        this.listenEvents();
      } else {
        this.tooltip.message = '';
        this.tooltipAssigned = false;
        this.unlistenEvents();
      }
    });
  }

  public ngOnInit(): void {
    if (this.linesCount <= 1) {
      this.renderer.addClass(this.elementRef.nativeElement, 'ellipsis-text');
    } else {
      this.renderer.addClass(this.elementRef.nativeElement, `ellipsis-text_multiline-${this.linesCount}`);
    }
  }

  public ngOnDestroy(): void {
    this.subscription.unsubscribe();
    this.unlistenEvents();
  }

  private listenEvents(): void {
    const mouseOverUnlistener: EventUnlistener = this.renderer.listen(this.elementRef.nativeElement, 'mouseover', () =>
      this.mouseOverHandler()
    );
    this.unlisteners.push(mouseOverUnlistener);

    const mouseLeaveUnlistener: EventUnlistener = this.renderer.listen(
      this.elementRef.nativeElement,
      'mouseleave',
      () => this.mouseLeaveHandler()
    );
    this.unlisteners.push(mouseLeaveUnlistener);
  }

  private unlistenEvents(): void {
    for (const unlistener of this.unlisteners) {
      unlistener();
    }
    this.unlisteners = [];
  }

  private mouseOverHandler(): void {
    this.tooltip.show();
  }

  private mouseLeaveHandler(): void {
    this.tooltip.hide();
  }
}
