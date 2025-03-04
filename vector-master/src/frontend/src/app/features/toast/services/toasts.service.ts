import { ComponentType, Overlay } from '@angular/cdk/overlay';
import { Inject, Injectable, Injector } from '@angular/core';
import { TOAST_MODULE_CONFIG_TOKEN } from '@app/constants';
import { ToastConfig, ToastModuleConfig } from '@app/declarations';
import { Toast, ToastRef } from '@app/declarations/classes/common';
import { take } from 'rxjs/operators';

import { ToastRefsService } from './toast-refs.service';

@Injectable({
  providedIn: 'root'
})
export class ToastsService {
  constructor(
    private readonly overlay: Overlay,
    private readonly injector: Injector,
    private readonly toastRefsService: ToastRefsService,
    @Inject(TOAST_MODULE_CONFIG_TOKEN) private readonly toastModuleConfig: ToastModuleConfig
  ) {}

  public open<componentT, dataT>(component: ComponentType<componentT>, toastConfig: ToastConfig<dataT>): void {
    const toast: Toast<componentT, dataT> = new Toast(
      component,
      toastConfig,
      this.overlay,
      this.injector,
      this.toastRefsService,
      this.toastModuleConfig
    );

    const toastRef: ToastRef = toast.open();
    const toastId: string = toast.getId();
    this.toastRefsService.addToastRef(toastId, toastRef);

    toastRef.closed$.subscribe(() => {
      this.toastRefsService.deleteToastRef(toastId);
      toast.destroy();
    });
  }

  public closeAll(): void {
    this.toastRefsService.toastRefs$
      .pipe(take(1))
      .subscribe((toastRefsMap: Map<string, ToastRef>) =>
        toastRefsMap.forEach((toastRef: ToastRef) => toastRef.close())
      );
  }
}
