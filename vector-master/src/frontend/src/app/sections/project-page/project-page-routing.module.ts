import { NgModule, Type } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { PermissionName, PermissionType } from '@app/declarations';
import { getPermissionString } from '@app/functions';
import { PermissionsGuard } from '@app/guards';

import { ProjectAnalyticsPageModule } from '../project-analytics-page/project-analytics-page.module';
import { ProjectDocumentsPageModule } from '../project-documents-page/project-documents-page.module';
import { ProjectStagesPageModule } from '../project-stages-page/project-stages-page.module';
import { ProjectPageComponent } from './project-page.component';

const routes: Routes = [
  {
    path: '',
    component: ProjectPageComponent,
    children: [
      {
        path: 'stages',
        data: {
          requiredPermissions: [getPermissionString(PermissionName.Stages, PermissionType.Read)]
        },
        canActivate: [PermissionsGuard],
        loadChildren: (): Promise<Type<ProjectStagesPageModule>> =>
          import('@app/sections/project-stages-page/project-stages-page.module').then(
            module => module.ProjectStagesPageModule
          )
      },
      {
        path: 'documents',
        data: {
          requiredPermissions: [getPermissionString(PermissionName.ProjectDocuments, PermissionType.Read)]
        },
        canActivate: [PermissionsGuard],
        loadChildren: (): Promise<Type<ProjectDocumentsPageModule>> =>
          import('@app/sections/project-documents-page/project-documents-page.module').then(
            module => module.ProjectDocumentsPageModule
          )
      },
      {
        path: 'analytics',
        data: {
          requiredPermissions: [getPermissionString(PermissionName.ProjectAnalytics, PermissionType.Read)]
        },
        canActivate: [PermissionsGuard],
        loadChildren: (): Promise<Type<ProjectAnalyticsPageModule>> =>
          import('@app/sections/project-analytics-page/project-analytics-page.module').then(
            module => module.ProjectAnalyticsPageModule
          )
      }
    ]
  }
];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule]
})
export class ProjectPageRoutingModule {}
