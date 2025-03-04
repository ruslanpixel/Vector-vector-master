import {
  AfterViewInit,
  ChangeDetectionStrategy,
  Component,
  ElementRef,
  OnDestroy,
  Renderer2,
  ViewChild
} from '@angular/core';
import { Margin } from '@app/declarations/interfaces/margin.interface';
import { filterNotNil, isNullOrUndefined } from '@app/functions';
import { combineLatest, Observable, Subscription } from 'rxjs';
import { filter, map, take } from 'rxjs/operators';

import { DocumentViewerService } from '../../services/document-viewer.service';

@Component({
  selector: 'app-document-viewer-body',
  templateUrl: './document-viewer-body.component.html',
  styleUrls: ['./document-viewer-body.component.scss'],
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class DocumentViewerBodyComponent implements AfterViewInit, OnDestroy {
  public readonly isLoading$: Observable<boolean> = combineLatest([
    this.documentViewerService.isLoading$,
    this.documentViewerService.documentIsSelected$
  ]).pipe(map(([isLoading, isSelected]) => isSelected && isLoading));

  public readonly isEmpty$: Observable<boolean> = this.documentViewerService.currentDocumentId$.pipe(
    map((currentDocumentId: string) => isNullOrUndefined(currentDocumentId))
  );

  public readonly documentIsUnknown$: Observable<boolean> = this.documentViewerService.documentIsUnknown$;

  public readonly documentIsNotSelected$: Observable<boolean> = this.documentViewerService.documentIsSelected$.pipe(
    map((isSelected: boolean) => !isSelected)
  );

  public readonly documentIsHidden$: Observable<boolean> = this.documentViewerService.documentIsHidden$;

  @ViewChild('documentWrapper', { static: true })
  private readonly documentWrapper: ElementRef<HTMLElement>;

  @ViewChild('canvasWrapper', { static: true })
  private readonly canvasWrapper: ElementRef<HTMLElement>;

  private readonly subscription: Subscription = new Subscription();

  constructor(private readonly documentViewerService: DocumentViewerService, private readonly renderer: Renderer2) {}

  public ngAfterViewInit(): void {
    this.setViewerBodyContext();
    this.initBodyControllers();
    this.subscription.add(this.handleDocumentSizeChanges());
  }

  public ngOnDestroy(): void {
    this.subscription.unsubscribe();
    this.destroyControllers();
  }

  public setViewerBodyContext(): void {
    this.documentViewerService.documentWrapper = this.documentWrapper;
    this.documentViewerService.canvasWrapper = this.canvasWrapper;
    this.documentViewerService.renderer = this.renderer;
  }

  public initBodyControllers(): void {
    this.documentViewerService.headerControlsIsReady$
      .pipe(
        filter(headerControlsIsReady => headerControlsIsReady),
        take(1)
      )
      .subscribe(() => {
        for (const bodyController of this.documentViewerService.bodyControllers) {
          bodyController.init();
        }
      });
  }

  public handleDocumentSizeChanges(): Subscription {
    return this.documentViewerService.documentSize$.pipe(filterNotNil()).subscribe(() => this.setPosition());
  }

  private setPosition(): void {
    requestAnimationFrame(() => {
      const margin: Margin = {
        horisontal: this.documentWrapper.nativeElement.clientWidth - this.canvasWrapper.nativeElement.offsetWidth,
        vertical: this.documentWrapper.nativeElement.clientHeight - this.canvasWrapper.nativeElement.offsetHeight
      };

      this.documentViewerService.documentMargin$.next(margin);

      this.setHorisontalMargin(margin.horisontal);
      this.setVerticalMargin(margin.vertical);
    });
  }

  private setHorisontalMargin(marginHorisontal: number): void {
    if (marginHorisontal >= 0) {
      const marginPx: number = marginHorisontal / 2;
      this.renderer.setStyle(this.canvasWrapper.nativeElement, 'margin-left', `${marginPx}px`);
      return;
    }

    this.renderer.setStyle(this.canvasWrapper.nativeElement, 'margin-left', `0px`);
  }

  private setVerticalMargin(marginVertical: number): void {
    if (marginVertical >= 0) {
      const marginPx: number = marginVertical / 2;
      this.renderer.setStyle(this.canvasWrapper.nativeElement, 'margin-top', `${marginPx}px`);
      return;
    }

    this.renderer.setStyle(this.canvasWrapper.nativeElement, 'margin-top', `0px`);
  }

  private destroyControllers(): void {
    for (const bodyController of this.documentViewerService.bodyControllers) {
      bodyController.destroy();
    }
    this.documentViewerService.bodyControllers = [];
  }
}
