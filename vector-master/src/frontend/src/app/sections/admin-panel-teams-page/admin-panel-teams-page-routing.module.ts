import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';

import { AdminPanelTeamsPageComponent } from './admin-panel-teams-page.component';

const routes: Routes = [
  {
    path: '',
    component: AdminPanelTeamsPageComponent
  }
];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule]
})
export class AdminPanelTeamsPageRoutingModule {}
