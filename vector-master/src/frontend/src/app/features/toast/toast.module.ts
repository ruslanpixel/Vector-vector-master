import { OverlayModule } from '@angular/cdk/overlay';
import { PortalModule } from '@angular/cdk/portal';
import { CommonModule } from '@angular/common';
import { ModuleWithProviders, NgModule } from '@angular/core';
import { TOAST_MODULE_CONFIG_TOKEN } from '@app/constants';
import { ToastModuleConfig } from '@app/declarations';

import { ToastContainerComponent } from './components/toast-container/toast-container.component';

@NgModule({
  declarations: [ToastContainerComponent],
  imports: [CommonModule, OverlayModule, PortalModule],
  exports: [OverlayModule, PortalModule],
  entryComponents: [ToastContainerComponent]
})
export class ToastModule {
  public static forRoot(toastConfig: ToastModuleConfig): ModuleWithProviders<ToastModule> {
    return {
      ngModule: ToastModule,
      providers: [
        {
          provide: TOAST_MODULE_CONFIG_TOKEN,
          useValue: toastConfig
        }
      ]
    };
  }
}
