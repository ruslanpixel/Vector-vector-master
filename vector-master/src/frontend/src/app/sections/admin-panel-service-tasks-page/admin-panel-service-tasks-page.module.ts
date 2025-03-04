import { CommonModule } from '@angular/common';
import { NgModule } from '@angular/core';
import { SharedModule } from '@app/shared/shared.module';

import { AdminPanelServiceTasksPageRoutingModule } from './admin-panel-service-tasks-page-routing.module';
import { AdminPanelServiceTasksPageComponent } from './admin-panel-service-tasks-page.component';
import { ServiceTaskCardComponent } from './components/service-task-card/service-task-card.component';

@NgModule({
  declarations: [AdminPanelServiceTasksPageComponent, ServiceTaskCardComponent],
  imports: [CommonModule, SharedModule, AdminPanelServiceTasksPageRoutingModule]
})
export class AdminPanelServiceTasksPageModule {}
