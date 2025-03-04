import { CommonModule } from '@angular/common';
import { CUSTOM_ELEMENTS_SCHEMA, NgModule } from '@angular/core';
import { SharedModule } from '@app/shared/shared.module';

import { MarkEditorComponent } from './mark-editor.component';

@NgModule({
  declarations: [MarkEditorComponent],
  imports: [CommonModule, SharedModule],
  entryComponents: [MarkEditorComponent],
  schemas: [CUSTOM_ELEMENTS_SCHEMA]
})
export class MarkEditorModule {}
