import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';

import { ProjectDocumentsPageComponent } from './project-documents-page.component';

const routes: Routes = [
  {
    path: '',
    component: ProjectDocumentsPageComponent
  }
];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule]
})
export class ProjectDocumentsPageRoutingModule {}
