import { OverlayModule } from '@angular/cdk/overlay';
import { PortalModule } from '@angular/cdk/portal';
import { CommonModule } from '@angular/common';
import { NgModule } from '@angular/core';

import { DrawerContainerComponent } from './components/drawer-container/drawer-container.component';

@NgModule({
  declarations: [DrawerContainerComponent],
  imports: [CommonModule, OverlayModule, PortalModule],
  exports: [OverlayModule, PortalModule],
  entryComponents: [DrawerContainerComponent]
})
export class DrawerModule {}
