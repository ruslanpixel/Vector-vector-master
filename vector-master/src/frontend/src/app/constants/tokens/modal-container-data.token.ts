import { InjectionToken } from '@angular/core';
import { ModalContainerData } from '@app/declarations';

export const MODAL_CONTAINER_DATA_TOKEN: InjectionToken<ModalContainerData<unknown>> = new InjectionToken<
  ModalContainerData<unknown>
>('MODAL_CONTAINER_DATA_TOKEN');
