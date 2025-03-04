import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { PermissionName, PermissionType } from '@app/declarations';
import { getPermissionString } from '@app/functions';
import { PermissionsGuard } from '@app/guards';
import { AdminPanelRolesPageResolver, CurerntRoleResolver, NewRoleResolver } from '@app/resolvers';

import { AdminPanelRolesPageComponent } from './admin-panel-roles-page.component';
import { RoleEditorComponent } from './components/role-editor/role-editor.component';

const routes: Routes = [
  {
    path: '',
    component: AdminPanelRolesPageComponent,
    resolve: {
      onStoreFill: AdminPanelRolesPageResolver
    },
    children: [
      {
        path: 'new',
        component: RoleEditorComponent,
        resolve: {
          onStoreFill: NewRoleResolver
        },
        data: {
          requiredPermissions: [getPermissionString(PermissionName.Roles, PermissionType.Edit)]
        },
        canActivate: [PermissionsGuard]
      },
      {
        path: ':roleId',
        component: RoleEditorComponent,
        resolve: {
          onStoreFill: CurerntRoleResolver
        }
      }
    ]
  }
];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule]
})
export class AdminPanelRolesPageRoutingModule {}
