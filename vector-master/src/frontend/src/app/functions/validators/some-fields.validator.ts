import { AbstractControl, FormGroup, ValidationErrors, ValidatorFn } from '@angular/forms';

export function someFieldsValidator(formFields: string[], validator: ValidatorFn): ValidatorFn {
  return (group: FormGroup): ValidationErrors | null => {
    const controls: AbstractControl[] = formFields.map((fieldName: string) => group.controls[fieldName]);
    const isValid: boolean = controls.some((control: AbstractControl) => validator(control) === null);

    return isValid ? null : { dateRangeInvalid: true };
  };
}
