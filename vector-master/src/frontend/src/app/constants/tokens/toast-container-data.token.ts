import { InjectionToken } from '@angular/core';
import { ToastContainerData } from '@app/declarations';

export const TOAST_CONTAINER_DATA_TOKEN: InjectionToken<ToastContainerData<unknown>> = new InjectionToken<
  ToastContainerData<unknown>
>('TOAST_CONTAINER_DATA_TOKEN');
