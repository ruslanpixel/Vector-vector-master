import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { MarkPageResolver } from '@app/resolvers';

import { DirectoriesMarkPageComponent } from './directories-mark-page.component';

const routes: Routes = [
  {
    path: '',
    pathMatch: 'prefix',
    data: { showLoader: false },
    component: DirectoriesMarkPageComponent,
    resolve: {
      onStoreFill: MarkPageResolver
    }
  }
];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule]
})
export class DirectoriesMarkPageRoutingModule {}
