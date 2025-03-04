import { TextFieldModule } from '@angular/cdk/text-field';
import { CommonModule } from '@angular/common';
import { CUSTOM_ELEMENTS_SCHEMA, NgModule } from '@angular/core';
import { SharedModule } from '@app/shared/shared.module';

import {
  DescriptionChangedComponent,
  NameChangedComponent,
  PeriodChangedComponent,
  TaskDateComponent,
  TaskDatesComponent,
  TaskDetailChecklistComponent,
  TaskDetailHistoryComponent,
  TaskDetailInfoComponent,
  TaskStatusChangedComponent,
  UserAttachedComponent,
  UserChangedComponent,
  UserDetachedComponent
} from './components';
import { TaskDateStatusComponent } from './components/task-date-status/task-date-status.component';
import { TaskDetailComponent } from './task-detail.component';

@NgModule({
  declarations: [
    TaskDetailChecklistComponent,
    TaskDetailComponent,
    TaskDetailInfoComponent,
    TaskDetailHistoryComponent,
    DescriptionChangedComponent,
    NameChangedComponent,
    PeriodChangedComponent,
    TaskStatusChangedComponent,
    UserAttachedComponent,
    UserDetachedComponent,
    UserChangedComponent,
    TaskDatesComponent,
    TaskDateComponent,
    TaskDateStatusComponent
  ],
  imports: [SharedModule, CommonModule, TextFieldModule],
  exports: [TaskDetailComponent],
  entryComponents: [TaskDetailComponent],
  schemas: [CUSTOM_ELEMENTS_SCHEMA]
})
export class TaskDetailModule {}
