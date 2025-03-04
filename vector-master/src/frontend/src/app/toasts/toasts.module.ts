import { CUSTOM_ELEMENTS_SCHEMA, NgModule } from '@angular/core';
import { SharedModule } from '@app/shared/shared.module';

import { AlertToastComponent } from './alert-toast';

const TOASTS: any[] = [AlertToastComponent];

@NgModule({
  declarations: TOASTS,
  imports: [SharedModule],
  exports: TOASTS,
  schemas: [CUSTOM_ELEMENTS_SCHEMA]
})
export class ToastsModule {}
