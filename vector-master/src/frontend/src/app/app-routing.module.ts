import { NgModule, Type } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { AuthGuard, NotAuthGuard } from '@meistersoft/auth-client';

import { LoginPageModule } from './sections/login-page/login-page.module';
import { SectionsModule } from './sections/sections.module';

const routes: Routes = [
  {
    path: 'login',
    loadChildren: (): Promise<Type<LoginPageModule>> =>
      import('@app/sections/login-page/login-page.module').then(module => module.LoginPageModule),
    canActivate: [AuthGuard]
  },
  {
    path: '',
    loadChildren: (): Promise<Type<SectionsModule>> =>
      import('@app/sections/sections.module').then(module => module.SectionsModule),
    canActivate: [NotAuthGuard]
  }
];

@NgModule({
  imports: [
    RouterModule.forRoot(routes, {
      scrollPositionRestoration: 'top',
      anchorScrolling: 'enabled'
    })
  ],
  exports: [RouterModule]
})
export class AppRoutingModule {}
