import { CommonModule } from '@angular/common';
import { CUSTOM_ELEMENTS_SCHEMA, NgModule } from '@angular/core';
import { SharedModule } from '@app/shared/shared.module';

import { TaskDetailModule } from '../../drawers/task-detail/task-detail.module';
import {
  AcceptingFilterComponent,
  CalendarCellComponent,
  CalendarHeaderCellComponent,
  ColorsInfoComponent,
  FilterComponent,
  FiltersComponent,
  LegendCellComponent,
  ProjectLegendCellComponent,
  ProjectsFilterComponent,
  StageCalendarCellComponent,
  StageLegendCellComponent,
  StageMarkCalendarCellComponent,
  StageMarkLegendCellComponent,
  TimeFundCalendarCellComponent,
  TimeFundComponent,
  TimeFundLegendCellComponent,
  TimeFundServiceTaskCalendarCellComponent,
  TimeFundServiceTaskLegendCellComponent,
  TimeFundTeamLegendCellComponent,
  TimeFundUserCalendarCellComponent,
  TimeFundUserLegendCellComponent,
  UserTaskCalendarCellComponent,
  UserTaskLegendCellComponent
} from './components';
import { PlanningPageRoutingModule } from './planning-page-routing.module';
import { PlanningPageComponent } from './planning-page.component';

@NgModule({
  declarations: [
    PlanningPageComponent,
    CalendarHeaderCellComponent,
    LegendCellComponent,
    CalendarCellComponent,
    ProjectLegendCellComponent,
    StageLegendCellComponent,
    StageMarkLegendCellComponent,
    UserTaskLegendCellComponent,
    StageCalendarCellComponent,
    StageMarkCalendarCellComponent,
    UserTaskCalendarCellComponent,
    ColorsInfoComponent,
    FiltersComponent,
    FilterComponent,
    ProjectsFilterComponent,
    AcceptingFilterComponent,
    TimeFundComponent,
    TimeFundLegendCellComponent,
    TimeFundTeamLegendCellComponent,
    TimeFundUserLegendCellComponent,
    TimeFundServiceTaskLegendCellComponent,
    TimeFundCalendarCellComponent,
    TimeFundUserCalendarCellComponent,
    TimeFundServiceTaskCalendarCellComponent
  ],
  imports: [PlanningPageRoutingModule, CommonModule, SharedModule, TaskDetailModule],
  schemas: [CUSTOM_ELEMENTS_SCHEMA],
  entryComponents: [TimeFundComponent]
})
export class PlanningPageModule {}
