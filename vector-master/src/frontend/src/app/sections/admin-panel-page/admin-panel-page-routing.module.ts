import { NgModule, Type } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { PermissionName, PermissionType } from '@app/declarations';
import { getPermissionString } from '@app/functions';
import { PermissionsGuard } from '@app/guards';

import { AdminPanelRolesPageModule } from '../admin-panel-roles-page/admin-panel-roles-page.module';
import { AdminPanelSchedulePageModule } from '../admin-panel-schedule-page/admin-panel-schedule-page.module';
import { AdminPanelServiceTasksPageModule } from '../admin-panel-service-tasks-page/admin-panel-service-tasks-page.module';
import { AdminPanelTeamsPageModule } from '../admin-panel-teams-page/admin-panel-teams-page.module';
import { AdminPanelUsersPageModule } from '../admin-panel-users-page/admin-panel-users-page.module';
import { AdminPanelPageComponent } from './admin-panel-page.component';

const routes: Routes = [
  {
    path: '',
    component: AdminPanelPageComponent,
    children: [
      {
        path: 'users',
        data: {
          requiredPermissions: [getPermissionString(PermissionName.Users, PermissionType.Read)]
        },
        canActivate: [PermissionsGuard],
        loadChildren: (): Promise<Type<AdminPanelUsersPageModule>> =>
          import('@app/sections/admin-panel-users-page/admin-panel-users-page.module').then(
            module => module.AdminPanelUsersPageModule
          )
      },
      {
        path: 'roles',
        data: {
          requiredPermissions: [getPermissionString(PermissionName.Roles, PermissionType.Read)]
        },
        canActivate: [PermissionsGuard],
        loadChildren: (): Promise<Type<AdminPanelRolesPageModule>> =>
          import('@app/sections/admin-panel-roles-page/admin-panel-roles-page.module').then(
            module => module.AdminPanelRolesPageModule
          )
      },
      {
        path: 'teams',
        data: {
          requiredPermissions: [getPermissionString(PermissionName.Teams, PermissionType.Read)]
        },
        canActivate: [PermissionsGuard],
        loadChildren: (): Promise<Type<AdminPanelTeamsPageModule>> =>
          import('@app/sections/admin-panel-teams-page/admin-panel-teams-page.module').then(
            module => module.AdminPanelTeamsPageModule
          )
      },
      {
        path: 'schedule',
        data: {
          requiredPermissions: [getPermissionString(PermissionName.Calendar, PermissionType.Read)]
        },
        canActivate: [PermissionsGuard],
        loadChildren: (): Promise<Type<AdminPanelSchedulePageModule>> =>
          import('@app/sections/admin-panel-schedule-page/admin-panel-schedule-page.module').then(
            module => module.AdminPanelSchedulePageModule
          )
      },
      {
        path: 'service-tasks',
        data: {
          requiredPermissions: [getPermissionString(PermissionName.ServiceTasks, PermissionType.Read)]
        },
        canActivate: [PermissionsGuard],
        loadChildren: (): Promise<Type<AdminPanelServiceTasksPageModule>> =>
          import('@app/sections/admin-panel-service-tasks-page/admin-panel-service-tasks-page.module').then(
            module => module.AdminPanelServiceTasksPageModule
          )
      }
    ]
  }
];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule]
})
export class AdminPanelPageRoutingModule {}
