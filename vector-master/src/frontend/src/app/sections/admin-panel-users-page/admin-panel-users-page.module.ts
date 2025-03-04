import { CUSTOM_ELEMENTS_SCHEMA, NgModule } from '@angular/core';
import { SharedModule } from '@app/shared/shared.module';

import { AdminPanelUsersPageRoutingModule } from './admin-panel-users-page-routing.module';
import { AdminPanelUsersPageComponent } from './admin-panel-users-page.component';
import { RolesCellComponent } from './components/roles-cell/roles-cell.component';

@NgModule({
  declarations: [AdminPanelUsersPageComponent, RolesCellComponent],
  imports: [SharedModule, AdminPanelUsersPageRoutingModule],
  schemas: [CUSTOM_ELEMENTS_SCHEMA]
})
export class AdminPanelUsersPageModule {}
