import { NgModule } from '@angular/core';
import { SharedModule } from '@app/shared/shared.module';
import { ResizableModule } from 'angular-resizable-element';

import { HeaderStatsComponent } from './components/header-stats/header-stats.component';
import { StageElementComponent } from './components/stage-element/stage-element.component';
import { ProjectStagesPageRoutingModule } from './project-stages-page-routing.module';
import { ProjectStagesPageComponent } from './project-stages-page.component';

@NgModule({
  imports: [SharedModule, ProjectStagesPageRoutingModule, ResizableModule],
  declarations: [ProjectStagesPageComponent, HeaderStatsComponent, StageElementComponent]
})
export class ProjectStagesPageModule {}
