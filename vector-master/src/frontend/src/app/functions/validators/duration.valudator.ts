import { AbstractControl, ValidationErrors, ValidatorFn } from '@angular/forms';
import { Duration } from '@app/declarations/interfaces/duration.interface';
import { isNullOrUndefined } from '@app/functions/is-null-or-undefined.function';
import { isAfter, isBefore } from 'date-fns';

export function durationValidator(limitations: Duration = null, innerLimitations: Duration = null): ValidatorFn {
  return (control: AbstractControl): ValidationErrors | null => {
    if (!control.value) {
      return null;
    }
    const duration: Duration = control.value as Duration;

    const isInvalid: boolean = isBefore(duration.end, duration.start);

    if (isInvalid) {
      return { invalid: true };
    }

    const isOuterInvalid: boolean =
      !isNullOrUndefined(limitations) &&
      (isBefore(duration.start, limitations.start) || isAfter(duration.end, limitations.end));

    if (isOuterInvalid) {
      return { outerLimitationsError: true };
    }

    const isInnerInvalid: boolean =
      !isNullOrUndefined(innerLimitations) &&
      (isAfter(duration.start, innerLimitations.start) || isBefore(duration.end, innerLimitations.end));

    if (isInnerInvalid) {
      return { innerLimitationsError: true };
    }

    return null;
  };
}
