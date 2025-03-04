import { NgModule, Type } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { ProjectStagePageResolver } from '@app/resolvers';

import { ProjectStagePageModule } from '../project-stage-page/project-stage-page.module';
import { ProjectStagesPageComponent } from './project-stages-page.component';

const routes: Routes = [
  {
    path: '',
    component: ProjectStagesPageComponent,
    children: [
      {
        path: ':stageId',
        resolve: {
          onStoreFill: ProjectStagePageResolver
        },
        loadChildren: (): Promise<Type<ProjectStagePageModule>> =>
          import('@app/sections/project-stage-page/project-stage-page.module').then(
            module => module.ProjectStagePageModule
          )
      }
    ]
  }
];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule]
})
export class ProjectStagesPageRoutingModule {}
