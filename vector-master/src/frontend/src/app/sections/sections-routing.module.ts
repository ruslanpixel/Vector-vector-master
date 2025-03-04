import { NgModule, Type } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { PermissionGroupName } from '@app/declarations';
import { CurrentUserGuard, PermissionGroupGuard } from '@app/guards';
import { AdminPanelPageResolver, AnalyticsPageResolver } from '@app/resolvers';
import { SectionsComponent } from '@app/sections/sections.component';

import { AdminPanelPageModule } from './admin-panel-page/admin-panel-page.module';
import { AnalyticsSectionModule } from './analytics-section/analytics-section.module';
import { DirectoriesPageModule } from './directories-page/directories-page.module';
import { DocumentsViewerPageModule } from './documents-viewer-page/documents-viewer-page.module';
import { PlanningPageModule } from './planning-page/planning-page.module';
import { ProjectsPageModule } from './projects-page/projects-page.module';
import { TimesheetPageModule } from './timesheet-page/timesheet-page.module';
import { WorkPlanReportModule } from './work-plan-report/work-plan-report.module';

const routes: Routes = [
  {
    path: '',
    component: SectionsComponent,
    canActivate: [CurrentUserGuard],
    children: [
      {
        path: 'admin-panel',
        resolve: {
          onStoreFill: AdminPanelPageResolver
        },
        data: {
          requiredPermissionGroupName: PermissionGroupName.AdminPanel
        },
        canActivate: [PermissionGroupGuard],
        loadChildren: (): Promise<Type<AdminPanelPageModule>> =>
          import('@app/sections/admin-panel-page/admin-panel-page.module').then(module => module.AdminPanelPageModule)
      },
      {
        path: 'planning',
        data: {
          requiredPermissionGroupName: PermissionGroupName.Planning
        },
        canActivate: [PermissionGroupGuard],
        loadChildren: (): Promise<Type<PlanningPageModule>> =>
          import('@app/sections/planning-page/planning-page.module').then(module => module.PlanningPageModule)
      },
      {
        path: 'projects',
        data: {
          requiredPermissionGroupName: PermissionGroupName.Projects
        },
        canActivate: [PermissionGroupGuard],
        loadChildren: (): Promise<Type<ProjectsPageModule>> =>
          import('@app/sections/projects-page/projects-page.module').then(module => module.ProjectsPageModule)
      },
      {
        path: 'timesheet',
        data: {
          requiredPermissionGroupName: PermissionGroupName.LaborAccounting
        },
        canActivate: [PermissionGroupGuard],
        loadChildren: (): Promise<Type<TimesheetPageModule>> =>
          import('@app/sections/timesheet-page/timesheet-page.module').then(module => module.TimesheetPageModule)
      },
      {
        path: 'document',
        loadChildren: (): Promise<Type<DocumentsViewerPageModule>> =>
          import('@app/sections/documents-viewer-page/documents-viewer-page.module').then(
            module => module.DocumentsViewerPageModule
          )
      },
      {
        path: 'work-plan',
        data: {
          requiredPermissionGroupName: PermissionGroupName.WorkPlan
        },
        canActivate: [PermissionGroupGuard],
        loadChildren: (): Promise<Type<WorkPlanReportModule>> =>
          import('@app/sections/work-plan-report/work-plan-report.module').then(module => module.WorkPlanReportModule)
      },
      {
        path: 'directories',

        data: {
          requiredPermissionGroupName: PermissionGroupName.Directories
        },
        canActivate: [PermissionGroupGuard],
        loadChildren: (): Promise<Type<DirectoriesPageModule>> =>
          import('@app/sections/directories-page/directories-page.module').then(module => module.DirectoriesPageModule)
      },
      {
        path: 'analytics',
        data: {
          requiredPermissionGroupName: PermissionGroupName.Analytics
        },
        canActivate: [PermissionGroupGuard],
        loadChildren: (): Promise<Type<AnalyticsSectionModule>> =>
          import('@app/sections/analytics-section/analytics-section.module').then(
            module => module.AnalyticsSectionModule
          ),
        resolve: {
          onStoreFill: AnalyticsPageResolver
        }
      }
    ]
  }
];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule]
})
export class SectionsRoutingModule {}
