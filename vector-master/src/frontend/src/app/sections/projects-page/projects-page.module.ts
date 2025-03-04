import { NgModule } from '@angular/core';
import { SharedModule } from '@app/shared/shared.module';

import { ProjectCardComponent } from './components/project-card/project-card.component';
import { ProjectsPageRoutingModule } from './projects-page-routing.module';
import { ProjectsPageComponent } from './projects-page.component';

@NgModule({
  imports: [SharedModule, ProjectsPageRoutingModule],
  declarations: [ProjectsPageComponent, ProjectCardComponent]
})
export class ProjectsPageModule {}
