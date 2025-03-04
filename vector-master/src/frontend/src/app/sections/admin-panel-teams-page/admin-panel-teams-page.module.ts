import { NgModule } from '@angular/core';
import { SharedModule } from '@app/shared/shared.module';

import { AdminPanelTeamsPageRoutingModule } from './admin-panel-teams-page-routing.module';
import { AdminPanelTeamsPageComponent } from './admin-panel-teams-page.component';
import { EmployeesListComponent } from './components/employees-list/employees-list.component';
import { TeamsListComponent } from './components/teams-list/teams-list.component';

@NgModule({
  declarations: [AdminPanelTeamsPageComponent, TeamsListComponent, EmployeesListComponent],
  imports: [SharedModule, AdminPanelTeamsPageRoutingModule]
})
export class AdminPanelTeamsPageModule {}
