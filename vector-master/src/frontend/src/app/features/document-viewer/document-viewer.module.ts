import { CommonModule } from '@angular/common';
import { CUSTOM_ELEMENTS_SCHEMA, NgModule } from '@angular/core';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { RouterModule } from '@angular/router';
import { ComponentsModule } from '@meistersoft/pupakit';

import { DocumentViewerBodyComponent } from './components/document-viewer-body/document-viewer-body.component';
import { DocumentViewerHeaderComponent } from './components/document-viewer-header/document-viewer-header.component';
import { DocumentViewerViewBlockComponent } from './components/document-viewer-view-block/document-viewer-view-block.component';
import { DocumentViewerComponent } from './components/document-viewer/document-viewer.component';
import { DocumentViewerHandControlComponent } from './components/header-controls/document-viewer-hand-control/document-viewer-hand-control.component';
import { DocumentViewerPaginationControlComponent } from './components/header-controls/document-viewer-pagination-control/document-viewer-pagination-control.component';
import { DocumentViewerScaleControlComponent } from './components/header-controls/document-viewer-scale-control/document-viewer-scale-control.component';
import { DocumentViewerSelectorControlComponent } from './components/header-controls/document-viewer-selector-control/document-viewer-selector-control.component';

@NgModule({
  declarations: [
    DocumentViewerComponent,
    DocumentViewerBodyComponent,
    DocumentViewerViewBlockComponent,
    DocumentViewerHeaderComponent,
    DocumentViewerScaleControlComponent,
    DocumentViewerHandControlComponent,
    DocumentViewerPaginationControlComponent,
    DocumentViewerSelectorControlComponent
  ],
  exports: [
    DocumentViewerComponent,
    DocumentViewerBodyComponent,
    DocumentViewerViewBlockComponent,
    DocumentViewerHeaderComponent,
    DocumentViewerScaleControlComponent,
    DocumentViewerHandControlComponent,
    DocumentViewerPaginationControlComponent,
    DocumentViewerSelectorControlComponent
  ],
  imports: [CommonModule, FormsModule, ReactiveFormsModule, RouterModule, ComponentsModule],
  schemas: [CUSTOM_ELEMENTS_SCHEMA]
})
export class DocumentViewerModule {}
