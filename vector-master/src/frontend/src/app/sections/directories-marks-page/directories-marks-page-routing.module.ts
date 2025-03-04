import { NgModule, Type } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { MarksPageResolver } from '@app/resolvers';

import { DirectoriesMarkPageModule } from '../directories-mark-page/directories-mark-page.module';
import { DirectoriesMarksPageComponent } from './directories-marks-page.component';

const routes: Routes = [
  {
    path: '',
    pathMatch: 'prefix',
    component: DirectoriesMarksPageComponent,
    resolve: {
      onStoreFill: MarksPageResolver
    },
    data: { showLoader: true },
    children: [
      {
        path: ':markId',
        loadChildren: (): Promise<Type<DirectoriesMarkPageModule>> =>
          import('../directories-mark-page/directories-mark-page.module').then(
            module => module.DirectoriesMarkPageModule
          )
      }
    ]
  }
];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule]
})
export class DirectoriesMarksPageRoutingModule {}
