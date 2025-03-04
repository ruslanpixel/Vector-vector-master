import { CommonModule } from '@angular/common';
import { NgModule } from '@angular/core';
import { ErrorPageRoutingModule } from '@app/sections/error-section/pages/error-page/error-page-routing.module';
import { SharedModule } from '@app/shared/shared.module';

import { Error404Component } from './error404/error404.component';

@NgModule({
  declarations: [Error404Component],
  imports: [CommonModule, SharedModule, ErrorPageRoutingModule]
})
export class ErrorPageModule {}
