import { NgModule } from '@angular/core';
import { SharedModule } from '@app/shared/shared.module';

import { ProjectPageRoutingModule } from './project-page-routing.module';
import { ProjectPageComponent } from './project-page.component';

@NgModule({
  imports: [SharedModule, ProjectPageRoutingModule],
  declarations: [ProjectPageComponent]
})
export class ProjectPageModule {}
