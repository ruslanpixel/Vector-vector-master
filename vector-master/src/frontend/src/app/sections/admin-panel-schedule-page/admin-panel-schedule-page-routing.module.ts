import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';

import { AdminPanelSchedulePageComponent } from './admin-panel-schedule-page.component';

const routes: Routes = [
  {
    path: '',
    component: AdminPanelSchedulePageComponent
  }
];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule]
})
export class AdminPanelSchedulePageRoutingModule {}
