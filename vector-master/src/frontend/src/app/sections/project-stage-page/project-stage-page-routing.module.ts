import { NgModule, Type } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';

import { ProjectStageWorkingGroupPageModule } from '../project-stage-working-group-page/project-stage-working-group-page.module';
import { ProjectStagePageComponent } from './project-stage-page.component';

const routes: Routes = [
  {
    path: '',
    component: ProjectStagePageComponent
  },
  {
    path: 'working-group',
    loadChildren: (): Promise<Type<ProjectStageWorkingGroupPageModule>> =>
      import('@app/sections/project-stage-working-group-page/project-stage-working-group-page.module').then(
        module => module.ProjectStageWorkingGroupPageModule
      )
  }
];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule]
})
export class ProjectStagePageRoutingModule {}
