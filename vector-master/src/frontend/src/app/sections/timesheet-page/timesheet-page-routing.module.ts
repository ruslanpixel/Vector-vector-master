import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { TimesheetPageResolver } from '@app/resolvers';

import { TimesheetPageComponent } from './timesheet-page.component';

const routes: Routes = [
  {
    path: '',
    pathMatch: 'full',
    component: TimesheetPageComponent,
    resolve: {
      onsStoreFill: TimesheetPageResolver
    },
    data: {
      showLoader: true
    }
  }
];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule]
})
export class TimesheetPageRoutingModule {}
