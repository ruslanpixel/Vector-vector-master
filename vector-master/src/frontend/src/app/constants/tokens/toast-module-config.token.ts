import { InjectionToken } from '@angular/core';
import { ToastModuleConfig } from '@app/declarations';

export const TOAST_MODULE_CONFIG_TOKEN: InjectionToken<ToastModuleConfig> = new InjectionToken(
  'TOAST_MODULE_CONFIG_TOKEN'
);
