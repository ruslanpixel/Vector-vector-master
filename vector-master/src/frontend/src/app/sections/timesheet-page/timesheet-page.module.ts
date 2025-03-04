import { ScrollingModule } from '@angular/cdk/scrolling';
import { CommonModule } from '@angular/common';
import { CUSTOM_ELEMENTS_SCHEMA, NgModule } from '@angular/core';
import { SharedModule } from '@app/shared/shared.module';

import { ColumnPlaceholderComponent } from './components/column-placeholder/column-placeholder.component';
import { FiltersComponent } from './components/filters/filters.component';
import { TaskCardComponent } from './components/task-card/task-card.component';
import { TimesheetPageRoutingModule } from './timesheet-page-routing.module';
import { TimesheetPageComponent } from './timesheet-page.component';

@NgModule({
  declarations: [TimesheetPageComponent, TaskCardComponent, ColumnPlaceholderComponent, FiltersComponent],
  imports: [CommonModule, SharedModule, ScrollingModule, TimesheetPageRoutingModule],
  schemas: [CUSTOM_ELEMENTS_SCHEMA]
})
export class TimesheetPageModule {}
