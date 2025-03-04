import { OverlayRef } from '@angular/cdk/overlay';
import { Subject } from 'rxjs';

export class ModalRef<returnDataT> {
  public readonly closed$: Subject<returnDataT> = new Subject();

  constructor(private readonly overlayRef: OverlayRef) {}

  public close(data: returnDataT = null): void {
    this.overlayRef.dispose();
    this.closed$.next(data);
    this.closed$.complete();
  }
}
