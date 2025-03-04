import { ChangeDetectionStrategy, ChangeDetectorRef, Component, OnDestroy, OnInit } from '@angular/core';
import { FormControl } from '@angular/forms';
import { REGEXP_PATTERNS } from '@app/constants/regexp-patterns.const';
import { DocumentViewerHeaderControlBase } from '@app/declarations/classes/abstract/document-viewer-header-control-base.class';
import { BodyController } from '@app/declarations/interfaces/body-controller.interface';
import { DocumentViewerService } from '@app/features/document-viewer/services/document-viewer.service';
import { isNullOrUndefined } from '@app/functions';
import { Observable, Subscription } from 'rxjs';
import { debounceTime, distinctUntilChanged, first, withLatestFrom } from 'rxjs/operators';

import { HandController } from '../../../body-controllers/hand-controller.class';
import { ScaleController } from '../../../body-controllers/scale-controller.class';

@Component({
  selector: 'app-document-viewer-scale-control',
  templateUrl: './document-viewer-scale-control.component.html',
  styleUrls: ['./document-viewer-scale-control.component.scss'],
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class DocumentViewerScaleControlComponent extends DocumentViewerHeaderControlBase implements OnInit, OnDestroy {
  public readonly isVisible$: Observable<boolean> = this.documentViewerService.controlsAreVisible$;
  public readonly control: FormControl = new FormControl();
  private readonly scale$: Observable<number> = this.documentViewerService.scale$;
  private readonly subscription: Subscription = new Subscription();
  private readonly userActionTimeout: number = 300;

  constructor(
    protected readonly documentViewerService: DocumentViewerService,
    private readonly changeDetectorRef: ChangeDetectorRef
  ) {
    super(documentViewerService);
  }

  protected setControllers(): BodyController[] {
    return [new ScaleController(this.documentViewerService), new HandController(this.documentViewerService)];
  }

  public ngOnInit(): void {
    this.setControllers();
    this.subscription.add(this.handleScaleChanges());
    this.subscription.add(this.handleControlChanges());
  }

  public ngOnDestroy(): void {
    this.subscription.unsubscribe();
  }

  public handleScaleChanges(): Subscription {
    return this.scale$.pipe(distinctUntilChanged()).subscribe((scale: number) => {
      this.control.setValue(scale);
    });
  }

  public handleControlChanges(): Subscription {
    return this.control.valueChanges
      .pipe(
        distinctUntilChanged(),
        debounceTime(this.userActionTimeout),
        withLatestFrom(this.documentViewerService.scale$)
      )
      .subscribe(([inputValue, scale]: [string, number]) => {
        this.setPageScale(inputValue, scale);
      });
  }

  public zoomOut(): void {
    this.documentViewerService.scale$.pipe(first()).subscribe((scale: number) => {
      const newScale: number = this.documentViewerService.getNewScale(scale - 1);
      this.setPageScale(newScale.toString(), scale);
    });
  }

  public zoomIn(): void {
    this.documentViewerService.scale$.pipe(first()).subscribe((scale: number) => {
      const newScale: number = this.documentViewerService.getNewScale(scale + 1);
      this.setPageScale(newScale.toString(), scale);
    });
  }

  private setPageScale(value: string, pageScale: number): void {
    const newPageScale: number = this.parseValueString(value);
    const isEmptyValue: boolean = Object.is(String(value).trim().length, 0);
    if (isEmptyValue) {
      return;
    }
    if (!REGEXP_PATTERNS.onlyNumbers.test(value)) {
      this.control.setValue(null);
      this.control.setValue(newPageScale);
      this.changeDetectorRef.detectChanges();
    }
    if (newPageScale === pageScale) {
      this.control.setValue(newPageScale);
      return;
    }
    this.documentViewerService.scale$.next(newPageScale);
  }

  private parseValueString(value: string): number {
    let newValue: string = value;
    if (isNullOrUndefined(newValue) || newValue.length === 0) {
      newValue = this.documentViewerService.minScale.toString();
    }
    let newPageScale: number = parseFloat(newValue);
    if (Number.isNaN(newPageScale)) {
      newPageScale = this.documentViewerService.minScale;
    }
    return this.documentViewerService.getNewScale(newPageScale);
  }
}
