import { OverlayModule } from '@angular/cdk/overlay';
import { PortalModule } from '@angular/cdk/portal';
import { CommonModule } from '@angular/common';
import { NgModule } from '@angular/core';

import { ModalContainerComponent } from './components/modal-container/modal-container.component';

@NgModule({
  declarations: [ModalContainerComponent],
  imports: [CommonModule, OverlayModule, PortalModule],
  exports: [OverlayModule, PortalModule],
  entryComponents: [ModalContainerComponent]
})
export class ModalModule {}
