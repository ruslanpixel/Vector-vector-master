import { CommonModule } from '@angular/common';
import { NgModule } from '@angular/core';
import { SharedModule } from '@app/shared/shared.module';

import { DirectoriesPageRoutingModule } from './directories-page-routing.module';
import { DirectoriesPageComponent } from './directories-page.component';

@NgModule({
  declarations: [DirectoriesPageComponent],
  imports: [SharedModule, CommonModule, DirectoriesPageRoutingModule]
})
export class DirectoriesPageModule {}
