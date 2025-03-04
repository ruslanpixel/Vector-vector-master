import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';

import { AdminPanelUsersPageComponent } from './admin-panel-users-page.component';

const routes: Routes = [
  {
    path: '',
    component: AdminPanelUsersPageComponent
  }
];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule]
})
export class AdminPanelUsersPageRoutingModule {}
