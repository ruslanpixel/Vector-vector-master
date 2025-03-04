import { CommonModule } from '@angular/common';
import { CUSTOM_ELEMENTS_SCHEMA, NgModule } from '@angular/core';
import { SharedModule } from '@app/shared/shared.module';

import {
  EditingStageMarksStepComponent,
  MarksSelectionStepComponent,
  ProjectSelectionStepComponent,
  StageSelectionStepComponent
} from './components';
import { StageMarkCreationWizardComponent } from './stage-mark-creation-wizard.component';

@NgModule({
  declarations: [
    StageMarkCreationWizardComponent,
    ProjectSelectionStepComponent,
    StageSelectionStepComponent,
    MarksSelectionStepComponent,
    EditingStageMarksStepComponent
  ],
  imports: [CommonModule, SharedModule],
  exports: [StageMarkCreationWizardComponent],
  entryComponents: [StageMarkCreationWizardComponent],
  schemas: [CUSTOM_ELEMENTS_SCHEMA]
})
export class StageMarkCreationWizardModule {}
