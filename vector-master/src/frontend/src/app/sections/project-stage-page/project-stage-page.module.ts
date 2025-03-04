import { NgModule } from '@angular/core';
import { SharedModule } from '@app/shared/shared.module';

import { DocumentsCardComponent } from './components/documents-card/documents-card.component';
import { ExpensesCardComponent } from './components/expenses-card/expenses-card.component';
import { FooterStatsComponent } from './components/footer-stats/footer-stats.component';
import { IncomesCardComponent } from './components/incomes-card/incomes-card.component';
import { TeamsCardComponent } from './components/teams-card/teams-card.component';
import { ProjectStagePageRoutingModule } from './project-stage-page-routing.module';
import { ProjectStagePageComponent } from './project-stage-page.component';

@NgModule({
  imports: [SharedModule, ProjectStagePageRoutingModule],
  declarations: [
    ProjectStagePageComponent,
    DocumentsCardComponent,
    ExpensesCardComponent,
    FooterStatsComponent,
    IncomesCardComponent,
    TeamsCardComponent
  ]
})
export class ProjectStagePageModule {}
