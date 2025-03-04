import { CommonModule } from '@angular/common';
import { NgModule } from '@angular/core';
import { SectionsRoutingModule } from '@app/sections/sections-routing.module';
import { SectionsComponent } from '@app/sections/sections.component';
import { SharedModule } from '@app/shared/shared.module';

@NgModule({
  declarations: [SectionsComponent],
  imports: [CommonModule, SharedModule, SectionsRoutingModule]
})
export class SectionsModule {}
