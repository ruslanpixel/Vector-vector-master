import { ValidatorFn, Validators } from '@angular/forms';

export const phoneValidator: ValidatorFn = Validators.pattern(/^([0-9]|\+)*$/);
