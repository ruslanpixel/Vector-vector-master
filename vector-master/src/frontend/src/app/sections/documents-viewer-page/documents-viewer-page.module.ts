import { CommonModule } from '@angular/common';
import { NgModule } from '@angular/core';
import { DocumentViewerModule } from '@app/features/document-viewer/document-viewer.module';
import { DocumentsViewerPageRoutingModule } from '@app/sections/documents-viewer-page/documents-viewer-page-routing.module';
import { SharedModule } from '@app/shared/shared.module';

import { DocumentViewerPageComponent } from './documents-viewer-page.component';

@NgModule({
  declarations: [DocumentViewerPageComponent],
  imports: [CommonModule, SharedModule, DocumentsViewerPageRoutingModule, DocumentViewerModule]
})
export class DocumentsViewerPageModule {}
