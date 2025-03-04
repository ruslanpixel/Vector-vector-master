import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';

import { ProjectAnalyticsPageComponent } from './project-analytics-page.component';

const routes: Routes = [
  {
    path: '',
    component: ProjectAnalyticsPageComponent
  }
];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule]
})
export class ProjectAnalyticsPageRoutingModule {}
