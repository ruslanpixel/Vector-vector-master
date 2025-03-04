import { AbstractControl, FormGroup, ValidationErrors, ValidatorFn } from '@angular/forms';
import { Duration } from '@app/declarations';
import { isBefore, isSameDay, isWithinRange, parse } from 'date-fns';

import { isNullOrUndefined } from '../is-null-or-undefined.function';

export function dateRangeValidator(
  startDateKey: string,
  endDateKey: string,
  limitations: Duration = null
): ValidatorFn {
  return (group: FormGroup): ValidationErrors | null => {
    const startDateField: AbstractControl = group.controls[startDateKey];
    const endDateField: AbstractControl = group.controls[endDateKey];

    const startDate: Date = parse(startDateField.value);
    const endDate: Date = parse(endDateField.value);

    const isBetween: (date: Date) => boolean = (date: Date): boolean => {
      return isWithinRange(date, limitations.start, limitations.end);
    };

    const isValid: boolean =
      isBefore(startDate, endDate) ||
      (isSameDay(startDate, endDate) &&
        (isNullOrUndefined(limitations) || (isBetween(startDate) && isBetween(endDate))));

    return isValid ? null : { dateRangeInvalid: true };
  };
}
