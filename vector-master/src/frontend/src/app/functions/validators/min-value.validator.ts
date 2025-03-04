import { AbstractControl, ValidationErrors, ValidatorFn } from '@angular/forms';

export function minValueValidator(minValue: number): ValidatorFn {
  return (control: AbstractControl): ValidationErrors | null => {
    if (control.value === undefined || minValue === undefined) {
      return null;
    }
    const value: number = parseFloat(control.value as string);
    return !isNaN(value) && value < minValue ? { minValue: { minValue, actual: control.value } } : null;
  };
}
