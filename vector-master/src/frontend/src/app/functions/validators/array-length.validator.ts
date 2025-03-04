import { AbstractControl, ValidationErrors, ValidatorFn } from '@angular/forms';

export function arrayLengthValidator(minValue: number, maxValue: number = Number.MAX_SAFE_INTEGER): ValidatorFn {
  return (control: AbstractControl): ValidationErrors | null => {
    const value: any = control.value;
    return Array.isArray(value) && value.length > minValue && value.length < maxValue ? null : { arrayLength: {} };
  };
}
