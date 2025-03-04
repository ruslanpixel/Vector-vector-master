import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { DocumentViewerPageComponent } from '@app/sections/documents-viewer-page/documents-viewer-page.component';

const routes: Routes = [
  {
    path: ':id',
    component: DocumentViewerPageComponent
  },
  {
    path: '**',
    redirectTo: '/404'
  }
];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule]
})
export class DocumentsViewerPageRoutingModule {}
