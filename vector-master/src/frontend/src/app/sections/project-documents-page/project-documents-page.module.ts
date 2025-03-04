import { NgModule } from '@angular/core';
import { SharedModule } from '@app/shared/shared.module';

import { DocumentRelationTypeComponent } from './components/document-relation-type/document-relation-type.component';
import { DocumentsListComponent } from './components/documents-list/documents-list.component';
import { ProjectDocumentsPageRoutingModule } from './project-documents-page-routing.module';
import { ProjectDocumentsPageComponent } from './project-documents-page.component';

@NgModule({
  imports: [SharedModule, ProjectDocumentsPageRoutingModule],
  declarations: [ProjectDocumentsPageComponent, DocumentsListComponent, DocumentRelationTypeComponent]
})
export class ProjectDocumentsPageModule {}
