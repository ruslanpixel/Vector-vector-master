import { CUSTOM_ELEMENTS_SCHEMA, NgModule } from '@angular/core';
import { SharedModule } from '@app/shared/shared.module';

import { AllowedUsersSelectorModalComponent } from './allowed-users-selector-modal';
import { ConfirmModalComponent } from './confirm-modal';
import { LaborPredictionStageMarkErrorTreeModalComponent } from './labor-prediction-stage-mark-error-tree-modal';
import { MessageModalComponent } from './message-modal';
import { PlanningDayStatusSelectorModalComponent } from './planning-day-status-selector-modal';
import { PlanningTimeSelectorModalComponent } from './planning-time-selector-modal';
import { ServiceTaskSelectorModalComponent } from './service-task-selector-modal';
import { TaskDateCommentsModalComponent } from './task-date-comments-modal';
import { TaskStatusMessageModalComponent } from './task-status-message-modal';

const MODALS: any[] = [
  ConfirmModalComponent,
  MessageModalComponent,
  TaskStatusMessageModalComponent,
  ServiceTaskSelectorModalComponent,
  LaborPredictionStageMarkErrorTreeModalComponent,
  TaskDateCommentsModalComponent,
  PlanningTimeSelectorModalComponent,
  PlanningDayStatusSelectorModalComponent,
  AllowedUsersSelectorModalComponent
];

@NgModule({
  declarations: MODALS,
  imports: [SharedModule],
  exports: MODALS,
  entryComponents: MODALS,
  schemas: [CUSTOM_ELEMENTS_SCHEMA]
})
export class ModalsModule {}
