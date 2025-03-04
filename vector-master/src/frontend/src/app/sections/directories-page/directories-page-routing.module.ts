import { NgModule, Type } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { PermissionName, PermissionType } from '@app/declarations';
import { getPermissionString } from '@app/functions';
import { PermissionsGuard } from '@app/guards';

import { DirectoriesContactsPageModule } from '../directories-contacts-page/directories-contacts-page.module';
import { DirectoriesMarksPageModule } from '../directories-marks-page/directories-marks-page.module';
import { DirectoriesPageComponent } from './directories-page.component';

const routes: Routes = [
  {
    path: '',
    pathMatch: 'prefix',
    component: DirectoriesPageComponent,
    children: [
      {
        path: 'marks',
        data: {
          requiredPermissions: [getPermissionString(PermissionName.Marks, PermissionType.Read)]
        },
        canActivate: [PermissionsGuard],
        loadChildren: (): Promise<Type<DirectoriesMarksPageModule>> =>
          import('../directories-marks-page/directories-marks-page.module').then(
            module => module.DirectoriesMarksPageModule
          )
      },
      {
        path: 'contacts',
        data: {
          requiredPermissions: [getPermissionString(PermissionName.Counterparties, PermissionType.Read)]
        },
        canActivate: [PermissionsGuard],
        loadChildren: (): Promise<Type<DirectoriesContactsPageModule>> =>
          import('./../directories-contacts-page/directories-contacts-page.module').then(
            module => module.DirectoriesContactsPageModule
          )
      }
    ]
  }
];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule]
})
export class DirectoriesPageRoutingModule {}
