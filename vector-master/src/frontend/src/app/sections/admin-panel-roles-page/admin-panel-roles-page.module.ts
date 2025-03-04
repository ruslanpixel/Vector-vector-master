import { CUSTOM_ELEMENTS_SCHEMA, NgModule } from '@angular/core';
import { SharedModule } from '@app/shared/shared.module';

import { AdminPanelRolesPageRoutingModule } from './admin-panel-roles-page-routing.module';
import { AdminPanelRolesPageComponent } from './admin-panel-roles-page.component';
import { PermissionSelectorComponent } from './components/permission-selector/permission-selector.component';
import { PermissionsSelectorComponent } from './components/permissions-selector/permissions-selector.component';
import { RoleEditorComponent } from './components/role-editor/role-editor.component';

@NgModule({
  declarations: [
    AdminPanelRolesPageComponent,
    RoleEditorComponent,
    PermissionsSelectorComponent,
    PermissionSelectorComponent
  ],
  imports: [SharedModule, AdminPanelRolesPageRoutingModule],
  schemas: [CUSTOM_ELEMENTS_SCHEMA]
})
export class AdminPanelRolesPageModule {}
