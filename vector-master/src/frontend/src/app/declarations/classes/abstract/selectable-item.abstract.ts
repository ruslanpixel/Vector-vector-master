import { ElementRef, OnDestroy } from '@angular/core';
import { Subscription } from 'rxjs';
import { filter } from 'rxjs/operators';

import { MultiselectionServiceBase } from './multiselection-service-base.abstract';

export abstract class SelectableItem<RangeItemT> implements OnDestroy {
  protected subscription: Subscription = new Subscription();

  constructor(
    protected readonly multiselectionService: MultiselectionServiceBase<RangeItemT>,
    protected readonly elementRef: ElementRef<HTMLElement>
  ) {
    this.subscription.add(this.handleMultiselectorMousePositionChanges()).add(this.handleSelectionCompleted());
  }

  protected abstract select(): void;
  protected abstract selectionCompleteHandler(range: RangeItemT[]): void;

  public ngOnDestroy(): void {
    this.subscription.unsubscribe();
  }

  private handleMultiselectorMousePositionChanges(): Subscription {
    return this.multiselectionService.multiselectorMousePosition$
      .pipe(filter((position: [number, number]) => this.isMouseInsideElement(position)))
      .subscribe(() => this.select());
  }

  private handleSelectionCompleted(): Subscription {
    return this.multiselectionService.selectionCompleted$.subscribe((range: RangeItemT[]) =>
      this.selectionCompleteHandler(range)
    );
  }

  private isMouseInsideElement([x, y]: [number, number]): boolean {
    const clientRect: ClientRect = this.elementRef.nativeElement.getBoundingClientRect();
    return (
      clientRect.top <= y &&
      clientRect.top + clientRect.height >= y &&
      clientRect.left <= x &&
      clientRect.left + clientRect.width >= x
    );
  }
}
