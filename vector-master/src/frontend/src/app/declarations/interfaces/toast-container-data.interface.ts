import { ComponentPortal } from '@angular/cdk/portal';

export interface ToastContainerData<componentT> {
  contentComponentPortal: ComponentPortal<componentT>;
}
