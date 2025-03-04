import { CommonModule } from '@angular/common';
import { NgModule } from '@angular/core';
import { LoadingOverlayComponent, NoRowsOverlayComponent } from '@app/shared/components/table-overlays';
import { SharedModule } from '@app/shared/shared.module';
import { AgGridModule } from 'ag-grid-angular';

import { TaskDetailModule } from '../../drawers/task-detail/task-detail.module';
import { AnalyticsPageComponent } from './analytics-page/analytics-page.component';
import { AnalyticsProjectTeamUsersTableComponent } from './analytics-project-team-users-table/analytics-project-team-users-table.component';
import { AnalyticsProjectTeamsGraphComponent } from './analytics-project-teams-page/analytics-project-teams-graph/analytics-project-teams-graph.component';
import { AnalyticsProjectTeamsPageComponent } from './analytics-project-teams-page/analytics-project-teams-page.component';
import { AnalyticsProjectTeamsTableComponent } from './analytics-project-teams-page/analytics-project-teams-table/analytics-project-teams-table.component';
import { AnalyticsProjectsGraphComponent } from './analytics-projects-page/analytics-projects-graph/analytics-projects-graph.component';
import { AnalyticsProjectsPageComponent } from './analytics-projects-page/analytics-projects-page.component';
import { AnalyticsProjectsTableComponent } from './analytics-projects-page/analytics-projects-table/analytics-projects-table.component';
import { AnalyticsSectionRoutingModule } from './analytics-section-routing.module';
import { AnalyticsTeamUsersGraphComponent } from './analytics-team-users-page/analytics-team-users-graph/analytics-team-users-graph.component';
import { AnalyticsTeamUsersPageComponent } from './analytics-team-users-page/analytics-team-users-page.component';
import { AnalyticsTeamUsersTableComponent } from './analytics-team-users-page/analytics-team-users-table/analytics-team-users-table.component';
import { AnalyticsTeamsPageComponent } from './analytics-teams-page/analytics-teams-page.component';
import { AnalyticsTeamsTableComponent } from './analytics-teams-page/analytics-teams-table/analytics-teams-table.component';
import { AnalyticsTeamsUserProjectsTableComponent } from './analytics-teams-user-projects-table/analytics-teams-user-projects-table.component';
import { AnalyticsUserTasksTableComponent } from './analytics-user-tasks-table/analytics-user-tasks-table.component';
import {
  AnalyticsProjectCellComponent,
  AnalyticsTaskCellComponent,
  AnalyticsTeamCellComponent,
  AnalyticsTeamsTeamCellComponent,
  AnalyticsTextCellComponent,
  AnalyticsTimeCellComponent,
  AnalyticsUserCellComponent
} from './components';
import { AnalyticsBreadcrumbComponent } from './components/breadcrumb/analytics-breadcrumb.component';

@NgModule({
  declarations: [
    AnalyticsPageComponent,
    AnalyticsBreadcrumbComponent,
    AnalyticsProjectsPageComponent,
    AnalyticsProjectsGraphComponent,
    AnalyticsProjectsTableComponent,
    AnalyticsProjectTeamsPageComponent,
    AnalyticsProjectTeamsTableComponent,
    AnalyticsProjectTeamsGraphComponent,
    AnalyticsProjectTeamUsersTableComponent,
    AnalyticsUserTasksTableComponent,
    AnalyticsTeamsPageComponent,
    AnalyticsTeamsTableComponent,
    AnalyticsTeamUsersPageComponent,
    AnalyticsTeamUsersTableComponent,
    AnalyticsTeamUsersGraphComponent,
    AnalyticsTeamsUserProjectsTableComponent,
    AnalyticsProjectCellComponent,
    AnalyticsTextCellComponent,
    AnalyticsTimeCellComponent,
    AnalyticsTeamCellComponent,
    AnalyticsTeamsTeamCellComponent,
    AnalyticsUserCellComponent,
    AnalyticsTaskCellComponent,
    NoRowsOverlayComponent,
    LoadingOverlayComponent
  ],
  imports: [
    SharedModule,
    CommonModule,
    TaskDetailModule,
    AgGridModule.withComponents([
      AnalyticsProjectCellComponent,
      AnalyticsTextCellComponent,
      AnalyticsTimeCellComponent,
      AnalyticsTeamCellComponent,
      AnalyticsUserCellComponent,
      AnalyticsTaskCellComponent,
      AnalyticsTeamsTeamCellComponent,
      NoRowsOverlayComponent,
      LoadingOverlayComponent
    ]),
    AnalyticsSectionRoutingModule
  ]
})
export class AnalyticsSectionModule {}
