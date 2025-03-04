import { CommonModule } from '@angular/common';
import { CUSTOM_ELEMENTS_SCHEMA, NgModule } from '@angular/core';
import { SharedModule } from '@app/shared/shared.module';

import { StageMarkDetailInfoComponent } from './components/stage-mark-detail-info/stage-mark-detail-info.component';
import { StageMarkDetailParametersComponent } from './components/stage-mark-detail-parameters/stage-mark-detail-parameters.component';
import { StageMarkStatusPickerComponent } from './components/stage-mark-status-picker/stage-mark-status-picker.component';
import { StageMarkDetailComponent } from './stage-mark-detail.component';

@NgModule({
  declarations: [
    StageMarkDetailComponent,
    StageMarkDetailInfoComponent,
    StageMarkDetailParametersComponent,
    StageMarkStatusPickerComponent
  ],
  imports: [SharedModule, CommonModule],
  exports: [StageMarkDetailComponent],
  entryComponents: [
    StageMarkDetailComponent,
    StageMarkDetailInfoComponent,
    StageMarkDetailParametersComponent,
    StageMarkStatusPickerComponent
  ],
  schemas: [CUSTOM_ELEMENTS_SCHEMA]
})
export class StageMarkDetailModule {}
