import { AbstractControl, ValidationErrors, ValidatorFn } from '@angular/forms';
import { isNullOrUndefined } from '@app/functions/is-null-or-undefined.function';

export function trimmedStringLengthValidator(minLength: number = 1, maxlength: number = Infinity): ValidatorFn {
  return (control: AbstractControl): ValidationErrors | null => {
    if (!control.value) {
      return null;
    }

    const trimmedValue: any = isNullOrUndefined(control.value) ? '' : control.value.trim();
    const isValid: boolean = minLength <= trimmedValue.length && trimmedValue.length <= maxlength;
    return isValid ? null : { required: true };
  };
}
