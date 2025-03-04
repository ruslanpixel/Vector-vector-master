import { AbstractControl, ValidationErrors, ValidatorFn } from '@angular/forms';

export function maxValueValidator(maxValue: number): ValidatorFn {
  return (control: AbstractControl): ValidationErrors | null => {
    if (control.value === undefined || maxValue === undefined) {
      return null;
    }
    const value: number = parseFloat(control.value as string);
    return !isNaN(value) && value > maxValue ? { maxValue: { maxValue, actual: control.value } } : null;
  };
}
