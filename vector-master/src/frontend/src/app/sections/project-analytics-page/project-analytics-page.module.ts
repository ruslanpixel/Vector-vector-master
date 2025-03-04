import { NgModule } from '@angular/core';
import { SharedModule } from '@app/shared/shared.module';

import { CardStatsComponent } from './components/card-stats/card-stats.component';
import { ProjectAnalyticsPageRoutingModule } from './project-analytics-page-routing.module';
import { ProjectAnalyticsPageComponent } from './project-analytics-page.component';

@NgModule({
  imports: [SharedModule, ProjectAnalyticsPageRoutingModule],
  declarations: [ProjectAnalyticsPageComponent, CardStatsComponent]
})
export class ProjectAnalyticsPageModule {}
