import { OverlayRef } from '@angular/cdk/overlay';
import { Subject } from 'rxjs';

export class ToastRef {
  public readonly closed$: Subject<void> = new Subject();
  public get rect(): DOMRect {
    return this.overlayRef.overlayElement.getBoundingClientRect();
  }

  public get id(): string {
    return this.toastId;
  }

  constructor(private readonly overlayRef: OverlayRef, private readonly toastId: string) {}
  public close(): void {
    this.overlayRef.detach();
    this.closed$.next();
    this.closed$.complete();
  }
}
