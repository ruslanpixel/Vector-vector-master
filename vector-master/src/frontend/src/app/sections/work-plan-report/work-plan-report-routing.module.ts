import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { WorkPlanReportPageResolver } from '@app/resolvers';
import { PageComponent } from '@app/sections/work-plan-report/page/page.component';

const routes: Routes = [
  {
    path: '',
    pathMatch: 'full',
    component: PageComponent,
    resolve: {
      onStoreFill: WorkPlanReportPageResolver
    }
  }
];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule]
})
export class WorkPlanReportRoutingModule {}
