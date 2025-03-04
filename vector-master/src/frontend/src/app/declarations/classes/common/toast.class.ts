import { Overlay, OverlayRef, PositionStrategy } from '@angular/cdk/overlay';
import { ComponentPortal, ComponentType, PortalInjector } from '@angular/cdk/portal';
import { Injector } from '@angular/core';
import { LAYOUT_HEADER_HEIGHT, TOAST_CONTAINER_DATA_TOKEN, TOAST_DATA_TOKEN } from '@app/constants';
import { ToastConfig, ToastContainerData, ToastModuleConfig } from '@app/declarations/interfaces';
import { ToastContainerComponent } from '@app/features/toast/components/toast-container/toast-container.component';
import { ToastRefsService } from '@app/features/toast/services/toast-refs.service';
import { isNullOrUndefined } from '@app/functions';
import { Guid } from 'guid-typescript';
import { Subscription } from 'rxjs';
import { delay, filter } from 'rxjs/operators';

import { ToastRef } from './toast-ref.class';

export class Toast<componentT, dataT> {
  private readonly id: string = Guid.create().toString();

  private readonly overlayRef: OverlayRef = this.overlay.create({
    positionStrategy: this.getPositionStrategy(),
    hasBackdrop: false
  });

  private readonly toastRef: ToastRef = new ToastRef(this.overlayRef, this.id);

  private readonly subscription: Subscription = new Subscription();

  constructor(
    private readonly component: ComponentType<componentT>,
    private readonly toastConfig: ToastConfig<dataT>,
    private readonly overlay: Overlay,
    private readonly injector: Injector,
    private readonly toastRefsService: ToastRefsService,
    private readonly toastModuleConfig: ToastModuleConfig
  ) {
    this.timeToDismissHandle(this.toastConfig.timeToDismiss);
    this.subscription.add(this.updatePosition()).add(this.removeToastIfHigherThanHeader());
  }

  public open(): ToastRef {
    this.overlayRef.attach(this.getComponentPortal());
    return this.toastRef;
  }

  public getId(): string {
    return this.id;
  }

  public destroy(): void {
    this.subscription.unsubscribe();
  }

  private getPositionStrategy(): PositionStrategy {
    return this.overlay
      .position()
      .global()
      .bottom(`${this.toastModuleConfig.bottom}px`)
      .right(`${this.toastModuleConfig.right}px`);
  }

  private getComponentPortal(): ComponentPortal<ToastContainerComponent<unknown>> {
    const portalInjector: PortalInjector = this.createToastContainerInjector();

    return new ComponentPortal(ToastContainerComponent, null, portalInjector);
  }

  private createToastContainerInjector(): PortalInjector {
    const contentComponentPortal: ComponentPortal<componentT> = this.createToastContentComponentPortal();

    const toastContainerData: ToastContainerData<componentT> = {
      contentComponentPortal
    };

    const injectionTokens: WeakMap<object, any> = new WeakMap();
    injectionTokens.set(TOAST_CONTAINER_DATA_TOKEN, toastContainerData);

    return new PortalInjector(this.injector, injectionTokens);
  }

  private createToastContentComponentPortal(): ComponentPortal<componentT> {
    const toastContentInjector: PortalInjector = this.createToastContentInjector();

    return new ComponentPortal(this.component, null, toastContentInjector);
  }

  private createToastContentInjector(): PortalInjector {
    const injectionTokens: WeakMap<object, any> = new WeakMap();

    injectionTokens.set(ToastRef, this.toastRef);
    injectionTokens.set(TOAST_DATA_TOKEN, this.toastConfig.data);

    return new PortalInjector(this.injector, injectionTokens);
  }

  private updateVerticalPosition(bottomPosition: number): void {
    this.overlayRef.updatePositionStrategy(
      this.overlay.position().global().bottom(`${bottomPosition}px`).right(`${this.toastModuleConfig.right}px`)
    );
  }

  private updatePosition(): Subscription {
    return this.toastRefsService.toastRefs$
      .pipe(
        filter(
          (toastRefsMap: Map<string, ToastRef>) =>
            toastRefsMap.size > 0 && !isNullOrUndefined(toastRefsMap.get(this.id))
        )
      )
      .subscribe((toastRefsMap: Map<string, ToastRef>) => {
        setTimeout(() => {
          const toastIds: string[] = Array.from(toastRefsMap.keys());
          const currentToastIndex: number = toastIds.indexOf(this.id);

          const toastRefsToCurrentToast: ToastRef[] = Array.from(toastRefsMap.values())
            .reverse()
            .slice(0, toastRefsMap.size - currentToastIndex);

          const toastsUnderCurrentToastHeightSum: number = toastRefsToCurrentToast.reduce(
            (sum: number, toast: ToastRef) => {
              if (toast.id === this.id) {
                return sum;
              }
              return sum + toast.rect.height;
            },
            0
          );
          const bottomPosition: number =
            toastsUnderCurrentToastHeightSum + this.toastModuleConfig.bottom * (toastRefsMap.size - currentToastIndex);

          this.updateVerticalPosition(bottomPosition);
        }, 0);
      });
  }

  private removeToastIfHigherThanHeader(): Subscription {
    return this.toastRefsService.toastRefs$
      .pipe(
        filter((toastRefsMap: Map<string, ToastRef>) => toastRefsMap.size > 0),
        delay(100)
      )
      .subscribe((toastRefsMap: Map<string, ToastRef>) => {
        const currentToast: ToastRef = toastRefsMap.get(this.id);

        if (!isNullOrUndefined(currentToast) && currentToast.rect.top < LAYOUT_HEADER_HEIGHT) {
          this.toastRef.close();
        }
      });
  }

  private timeToDismissHandle(timeToDismiss: number): void {
    if (isNullOrUndefined(timeToDismiss)) {
      return;
    }
    setTimeout(() => {
      this.toastRef.close();
    }, timeToDismiss);
  }
}
