import { CommonModule } from '@angular/common';
import { NgModule } from '@angular/core';
import { SharedModule } from '@app/shared/shared.module';
import { ResizableModule } from 'angular-resizable-element';

import { TaskDetailModule } from '../../drawers/task-detail/task-detail.module';
import { HintInformationComponent, TableColumnsSelectorComponent } from './components';
import { DataViewTableComponent } from './data-view-table/data-view-table.component';
import { HeaderCellComponent } from './header-cell/header-cell.component';
import { PageComponent } from './page/page.component';
import { SkeletonCellComponent } from './skeleton-cell/skeleton-cell.component';
import { WorkPlanReportRoutingModule } from './work-plan-report-routing.module';

@NgModule({
  declarations: [
    PageComponent,
    SkeletonCellComponent,
    HeaderCellComponent,
    DataViewTableComponent,
    HintInformationComponent,
    TableColumnsSelectorComponent
  ],
  imports: [CommonModule, SharedModule, TaskDetailModule, ResizableModule, WorkPlanReportRoutingModule]
})
export class WorkPlanReportModule {}
