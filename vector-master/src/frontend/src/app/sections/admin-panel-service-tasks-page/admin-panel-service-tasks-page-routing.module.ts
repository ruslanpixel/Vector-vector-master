import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { AdminPanelServiceTasksPageResolver } from '@app/resolvers';

import { AdminPanelServiceTasksPageComponent } from './admin-panel-service-tasks-page.component';

const routes: Routes = [
  {
    path: '',
    component: AdminPanelServiceTasksPageComponent,
    resolve: {
      onStoreFill: AdminPanelServiceTasksPageResolver
    }
  }
];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule]
})
export class AdminPanelServiceTasksPageRoutingModule {}
