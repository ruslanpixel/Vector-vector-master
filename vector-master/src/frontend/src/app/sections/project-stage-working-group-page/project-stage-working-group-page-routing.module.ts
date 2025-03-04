import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';

import { ProjectStageWorkingGroupPageComponent } from './project-stage-working-group-page.component';

const routes: Routes = [
  {
    path: '',
    component: ProjectStageWorkingGroupPageComponent
  }
];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule]
})
export class ProjectStageWorkingGroupPageRoutingModule {}
