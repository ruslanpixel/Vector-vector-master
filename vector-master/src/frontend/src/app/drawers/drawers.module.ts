import { NgModule } from '@angular/core';

import { MarkEditorModule } from './mark-editor/mark-editor.module';
import { PerformerSelectModule } from './performer-select/performer-select.module';
import { StageMarkCreationWizardModule } from './stage-mark-creation-wizard/stage-mark-creation-wizard.module';
import { StageMarkDetailModule } from './stage-mark-detail/stage-mark-detail.module';
import { TaskDetailModule } from './task-detail/task-detail.module';

const DRAWERS: any[] = [
  TaskDetailModule,
  StageMarkCreationWizardModule,
  PerformerSelectModule,
  MarkEditorModule,
  StageMarkDetailModule
];

@NgModule({
  imports: [...DRAWERS],
  exports: [...DRAWERS]
})
export class DrawersModule {}
