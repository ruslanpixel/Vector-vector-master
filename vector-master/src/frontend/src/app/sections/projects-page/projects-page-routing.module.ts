import { NgModule, Type } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { ProjectPageResolver, ProjectsPageResolver } from '@app/resolvers';

import { ProjectPageModule } from '../project-page/project-page.module';
import { ProjectsPageComponent } from './projects-page.component';

const routes: Routes = [
  {
    path: '',
    resolve: {
      onStoreFill: ProjectsPageResolver
    },
    data: {
      showLoader: true
    },
    component: ProjectsPageComponent
  },
  {
    path: ':projectId',
    resolve: {
      onStoreFill: ProjectPageResolver
    },
    loadChildren: (): Promise<Type<ProjectPageModule>> =>
      import('@app/sections/project-page/project-page.module').then(module => module.ProjectPageModule)
  }
];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule]
})
export class ProjectsPageRoutingModule {}
