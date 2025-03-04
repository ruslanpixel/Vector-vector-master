import { NgModule } from '@angular/core';
import { SharedModule } from '@app/shared/shared.module';

import { AdminPanelSchedulePageRoutingModule } from './admin-panel-schedule-page-routing.module';
import { AdminPanelSchedulePageComponent } from './admin-panel-schedule-page.component';
import { ScheduleLegendComponent } from './components/schedule-legend/schedule-legend.component';
import { WorkScheduleElementComponent } from './components/work-schedule-element/work-schedule-element.component';
import { WorkScheduleComponent } from './components/work-schedule/work-schedule.component';

@NgModule({
  declarations: [
    AdminPanelSchedulePageComponent,
    WorkScheduleComponent,
    WorkScheduleElementComponent,
    ScheduleLegendComponent
  ],
  imports: [SharedModule, AdminPanelSchedulePageRoutingModule]
})
export class AdminPanelSchedulePageModule {}
