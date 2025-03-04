import { CommonModule } from '@angular/common';
import { CUSTOM_ELEMENTS_SCHEMA, NgModule } from '@angular/core';
import { SharedModule } from '@app/shared/shared.module';

import { PerformerTeamRowComponent, PerformerUserRowComponent } from './components';
import { PerformerSelectComponent } from './performer-select.component';

@NgModule({
  declarations: [PerformerSelectComponent, PerformerTeamRowComponent, PerformerUserRowComponent],
  imports: [CommonModule, SharedModule],
  exports: [PerformerSelectComponent],
  entryComponents: [PerformerSelectComponent],
  schemas: [CUSTOM_ELEMENTS_SCHEMA]
})
export class PerformerSelectModule {}
