import { NgModule } from '@angular/core';
import { SharedModule } from '@app/shared/shared.module';
import { AgGridModule } from 'ag-grid-angular';

import { DateCellComponent } from './components/date-cell/date-cell.component';
import { ExpandCellComponent } from './components/expand-cell/expand-cell.component';
import { HeaderFilterCellComponent } from './components/header-filter-cell/header-filter-cell.component';
import { MarkMenuCellComponent } from './components/mark-menu-cell/mark-menu-cell.component';
import { NameCellComponent } from './components/name-cell/name-cell.component';
import { PerformerCellComponent } from './components/performer-cell/performer-cell.component';
import { StatusCellComponent } from './components/status-cell/status-cell.component';
import { ProjectStageWorkingGroupPageRoutingModule } from './project-stage-working-group-page-routing.module';
import { ProjectStageWorkingGroupPageComponent } from './project-stage-working-group-page.component';

@NgModule({
  imports: [
    SharedModule,
    ProjectStageWorkingGroupPageRoutingModule,
    AgGridModule.withComponents([
      ExpandCellComponent,
      NameCellComponent,
      DateCellComponent,
      StatusCellComponent,
      HeaderFilterCellComponent,
      MarkMenuCellComponent,
      PerformerCellComponent
    ])
  ],
  declarations: [
    ProjectStageWorkingGroupPageComponent,
    ExpandCellComponent,
    NameCellComponent,
    DateCellComponent,
    StatusCellComponent,
    HeaderFilterCellComponent,
    MarkMenuCellComponent,
    PerformerCellComponent
  ]
})
export class ProjectStageWorkingGroupPageModule {}
