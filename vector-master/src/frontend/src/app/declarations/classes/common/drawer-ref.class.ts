import { OverlayRef } from '@angular/cdk/overlay';
import { Subject } from 'rxjs';

export class DrawerRef {
  public readonly closed$: Subject<void> = new Subject();

  constructor(private readonly overlayRef: OverlayRef) {}

  public close(): void {
    this.overlayRef.dispose();
    this.closed$.next();
    this.closed$.complete();
  }
}
