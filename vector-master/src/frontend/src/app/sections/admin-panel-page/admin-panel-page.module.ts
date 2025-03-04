import { CUSTOM_ELEMENTS_SCHEMA, NgModule } from '@angular/core';
import { SharedModule } from '@app/shared/shared.module';

import { AdminPanelPageRoutingModule } from './admin-panel-page-routing.module';
import { AdminPanelPageComponent } from './admin-panel-page.component';

@NgModule({
  declarations: [AdminPanelPageComponent],
  imports: [SharedModule, AdminPanelPageRoutingModule],
  schemas: [CUSTOM_ELEMENTS_SCHEMA]
})
export class AdminPanelPageModule {}
