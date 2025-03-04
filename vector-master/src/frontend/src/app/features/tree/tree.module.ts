import { ScrollingModule as ExperimentalScrollingModule } from '@angular/cdk-experimental/scrolling';
import { ScrollingModule } from '@angular/cdk/scrolling';
import { CommonModule } from '@angular/common';
import { CUSTOM_ELEMENTS_SCHEMA, NgModule } from '@angular/core';
import { ComponentsModule } from '@meistersoft/pupakit';

import { TreeComponent } from './components/tree/tree.component';

@NgModule({
  declarations: [TreeComponent],
  imports: [CommonModule, ScrollingModule, ExperimentalScrollingModule, ComponentsModule],
  exports: [TreeComponent],
  schemas: [CUSTOM_ELEMENTS_SCHEMA]
})
export class TreeModule {}
