import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { PlanningPageResolver } from '@app/resolvers';

import { PlanningPageComponent } from './planning-page.component';

const routes: Routes = [
  {
    path: '',
    pathMatch: 'full',
    component: PlanningPageComponent,
    resolve: {
      onsStoreFill: PlanningPageResolver
    },
    data: {
      showLoader: false
    }
  }
];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule]
})
export class PlanningPageRoutingModule {}
