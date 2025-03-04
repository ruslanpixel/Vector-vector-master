import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { DirectoriesContactsPageResolver } from '@app/resolvers';

import { DirectoriesContactsPageComponent } from './directories-contacts-page.component';

const routes: Routes = [
  {
    path: '',
    pathMatch: 'prefix',
    component: DirectoriesContactsPageComponent,
    resolve: {
      onStoreFill: DirectoriesContactsPageResolver
    },
    data: { showLoader: true }
  }
];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule]
})
export class DirectoriesContactsPageRoutingModule {}
