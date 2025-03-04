import { CommonModule } from '@angular/common';
import { CUSTOM_ELEMENTS_SCHEMA, NgModule } from '@angular/core';
import { SharedModule } from '@app/shared/shared.module';
import { ResizableModule } from 'angular-resizable-element';

import { DirectoriesMarksPageRoutingModule } from './directories-marks-page-routing.module';
import { DirectoriesMarksPageComponent } from './directories-marks-page.component';

@NgModule({
  declarations: [DirectoriesMarksPageComponent],
  imports: [CommonModule, SharedModule, ResizableModule, DirectoriesMarksPageRoutingModule],
  schemas: [CUSTOM_ELEMENTS_SCHEMA]
})
export class DirectoriesMarksPageModule {}
