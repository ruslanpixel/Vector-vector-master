import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';

import { AnalyticsPageComponent } from './analytics-page/analytics-page.component';
import { AnalyticsProjectTeamUsersTableComponent } from './analytics-project-team-users-table/analytics-project-team-users-table.component';
import { AnalyticsProjectTeamsPageComponent } from './analytics-project-teams-page/analytics-project-teams-page.component';
import { AnalyticsProjectsPageComponent } from './analytics-projects-page/analytics-projects-page.component';
import { AnalyticsTeamUsersPageComponent } from './analytics-team-users-page/analytics-team-users-page.component';
import { AnalyticsTeamsPageComponent } from './analytics-teams-page/analytics-teams-page.component';
import { AnalyticsTeamsUserProjectsTableComponent } from './analytics-teams-user-projects-table/analytics-teams-user-projects-table.component';
import { AnalyticsUserTasksTableComponent } from './analytics-user-tasks-table/analytics-user-tasks-table.component';

const routes: Routes = [
  {
    path: '',
    component: AnalyticsPageComponent,
    children: [
      { path: '', redirectTo: 'projects', pathMatch: 'full' },
      {
        path: 'projects',
        component: AnalyticsProjectsPageComponent
      },
      {
        path: 'projects/:projectId',
        component: AnalyticsProjectTeamsPageComponent
      },
      {
        path: 'projects/:projectId/teams/:teamId',
        component: AnalyticsProjectTeamUsersTableComponent
      },
      {
        path: 'projects/:projectId/teams/:teamId/users/:userId',
        component: AnalyticsUserTasksTableComponent
      },
      {
        path: 'teams',
        component: AnalyticsTeamsPageComponent
      },
      {
        path: 'teams/:teamId',
        component: AnalyticsTeamUsersPageComponent
      },
      {
        path: 'teams/:teamId/users/:userId',
        component: AnalyticsTeamsUserProjectsTableComponent
      }
    ]
  },
  {
    path: '**',
    redirectTo: '/404'
  }
];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule]
})
export class AnalyticsSectionRoutingModule {}
