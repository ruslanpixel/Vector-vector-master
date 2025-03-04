import { CommonModule } from '@angular/common';
import { CUSTOM_ELEMENTS_SCHEMA, NgModule } from '@angular/core';
import { SharedModule } from '@app/shared/shared.module';

import { ChecklistComponent } from './components/checklist/checklist.component';
import { ActionCellComponent } from './components/checklist/components/action-cell/action-cell.component';
import { CheckboxCellComponent } from './components/checklist/components/checkbox-cell/checkbox-cell.component';
import { TextCellComponent } from './components/checklist/components/text-cell/text-cell.component';
import { DirectoriesTeamsListComponent } from './components/directories-teams-list/directories-teams-list.component';
import { LaborPredictionCheckErrorsComponent } from './components/labor-prediction-check-errors/labor-prediction-check-errors.component';
import { MarkParameterComponent } from './components/mark-parameter/mark-parameter.component';
import { MarkParametersComponent } from './components/mark-parameters/mark-parameters.component';
import { TasksComponent } from './components/tasks/tasks.component';
import { DirectoriesMarkPageRoutingModule } from './directories-mark-page-routing.module';
import { DirectoriesMarkPageComponent } from './directories-mark-page.component';

@NgModule({
  declarations: [
    DirectoriesMarkPageComponent,
    TasksComponent,
    DirectoriesTeamsListComponent,
    ChecklistComponent,
    CheckboxCellComponent,
    TextCellComponent,
    ActionCellComponent,
    MarkParametersComponent,
    MarkParameterComponent,
    LaborPredictionCheckErrorsComponent
  ],
  imports: [CommonModule, SharedModule, DirectoriesMarkPageRoutingModule],
  schemas: [CUSTOM_ELEMENTS_SCHEMA]
})
export class DirectoriesMarkPageModule {}
