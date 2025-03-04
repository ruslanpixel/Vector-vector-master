import { Overlay, OverlayRef, PositionStrategy } from '@angular/cdk/overlay';
import { ComponentPortal, ComponentType, PortalInjector } from '@angular/cdk/portal';
import { Injector } from '@angular/core';
import { MODAL_CONTAINER_DATA_TOKEN, MODAL_DATA_TOKEN } from '@app/constants';
import { ModalConfig, ModalContainerData } from '@app/declarations/interfaces';
import { ModalContainerComponent } from '@app/features/modal/components/modal-container/modal-container.component';
import { isNullOrUndefined } from '@app/functions';
import { Guid } from 'guid-typescript';

import { ModalRef } from './modal-ref.class';

export class Modal<componentT, dataT, returnDataT> {
  private readonly id: string;

  private readonly overlayRef: OverlayRef = this.overlay.create({
    positionStrategy: this.getPositionStrategy(),
    hasBackdrop: this.modalConfig.hasBackdrop,
    backdropClass: this.modalConfig.isBackdropTransparent
      ? 'cdk-overlay-transparent-backdrop'
      : 'cdk-overlay-dark-backdrop'
  });

  private readonly modalRef: ModalRef<returnDataT> = new ModalRef(this.overlayRef);

  constructor(
    private readonly component: ComponentType<componentT>,
    private readonly modalConfig: ModalConfig<dataT>,
    private readonly overlay: Overlay,
    private readonly injector: Injector
  ) {
    this.id = Guid.create().toString();
    this.handleBackdropClick();
  }

  public open(): ModalRef<returnDataT> {
    this.overlayRef.attach(this.getComponentPortal());
    return this.modalRef;
  }

  public getId(): string {
    return this.id;
  }

  private getPositionStrategy(): PositionStrategy {
    if (isNullOrUndefined(this.modalConfig.position)) {
      return this.overlay.position().global().centerHorizontally().centerVertically();
    }
    return this.overlay
      .position()
      .flexibleConnectedTo({ x: this.modalConfig.position[0], y: this.modalConfig.position[1] })
      .withPush(true)
      .withViewportMargin(this.modalConfig.viewportMarginPx)
      .withPositions([
        {
          originX: 'start',
          originY: 'top',
          overlayX: 'start',
          overlayY: 'top'
        }
      ]);
  }

  private getComponentPortal(): ComponentPortal<ModalContainerComponent<unknown>> {
    const portalInjector: PortalInjector = this.createModalContainerInjector();

    return new ComponentPortal(ModalContainerComponent, null, portalInjector);
  }

  private createModalContainerInjector(): PortalInjector {
    const contentComponentPortal: ComponentPortal<componentT> = this.createModalContentCOmponentPortal();

    const modalContainerData: ModalContainerData<componentT> = {
      contentComponentPortal
    };

    const injectionTokens: WeakMap<object, any> = new WeakMap();
    injectionTokens.set(MODAL_CONTAINER_DATA_TOKEN, modalContainerData);

    return new PortalInjector(this.injector, injectionTokens);
  }

  private createModalContentCOmponentPortal(): ComponentPortal<componentT> {
    const modalContentInjector: PortalInjector = this.createModalContentInjector();

    return new ComponentPortal(this.component, null, modalContentInjector);
  }

  private createModalContentInjector(): PortalInjector {
    const injectionTokens: WeakMap<object, any> = new WeakMap();

    injectionTokens.set(ModalRef, this.modalRef);
    injectionTokens.set(MODAL_DATA_TOKEN, this.modalConfig.data);

    return new PortalInjector(this.injector, injectionTokens);
  }

  private handleBackdropClick(): void {
    if (!this.modalConfig.closeOnBackdropClick) {
      return;
    }
    this.overlayRef.backdropClick().subscribe(() => this.modalRef.close());
  }
}
