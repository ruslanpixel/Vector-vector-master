import { ComponentType, Overlay } from '@angular/cdk/overlay';
import { Injectable, Injector } from '@angular/core';
import { ModalConfig } from '@app/declarations';
import { ModalRef } from '@app/declarations/classes/common';
import { Modal } from '@app/declarations/classes/common/modal.class';
import { Observable, Subscriber, TeardownLogic } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class ModalsService {
  private readonly modalRefs: Map<string, ModalRef<unknown>> = new Map();

  public get openedModalsExists(): boolean {
    return this.modalRefs.size > 0;
  }

  constructor(private readonly overlay: Overlay, private readonly injector: Injector) {}

  public open<componentT, dataT, returnDataT>(
    component: ComponentType<componentT>,
    modalConfig: ModalConfig<dataT>
  ): Observable<returnDataT> {
    const modal: Modal<componentT, dataT, returnDataT> = new Modal(component, modalConfig, this.overlay, this.injector);

    const modalRef: ModalRef<returnDataT> = modal.open();
    this.modalRefs.set(modal.getId(), modalRef);

    return new Observable<returnDataT>(
      (subscriber: Subscriber<returnDataT>): TeardownLogic => {
        modalRef.closed$.subscribe((data: returnDataT) => {
          this.modalRefs.delete(modal.getId());
          subscriber.next(data);
          subscriber.complete();
        });
      }
    );
  }

  public closeAll(): void {
    this.modalRefs.forEach((modalRef: ModalRef<unknown>) => modalRef.close());
  }
}
