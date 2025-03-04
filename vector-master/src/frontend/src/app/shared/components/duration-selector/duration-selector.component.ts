import { ChangeDetectionStrategy, ChangeDetectorRef, Component, Input, OnInit, Optional, Self } from '@angular/core';
import {
  AbstractControl,
  ControlValueAccessor,
  FormControl,
  NgControl,
  ValidationErrors,
  ValidatorFn
} from '@angular/forms';
import { Duration } from '@app/declarations';
import { isNullOrUndefined } from '@app/functions';
import { clearDuration } from '@app/functions/clear-duration.function';
import { notNil } from '@app/functions/rxjs-operators/not-nil';
import { addDays, differenceInCalendarDays, isAfter, isBefore, isSameDay, isWithinRange } from 'date-fns';
import { filter } from 'rxjs/operators';
import { SatDatepickerRangeValue } from 'saturn-datepicker';

@Component({
  selector: 'app-duration-selector',
  templateUrl: './duration-selector.component.html',
  styleUrls: ['./duration-selector.component.scss'],
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class DurationSelectorComponent implements OnInit, ControlValueAccessor {
  @Input() public limitations: Duration = null;
  @Input() public innerLimitations: Duration = null;
  @Input() public showErrors: boolean = true;
  public readonly durationSelector: FormControl = new FormControl(null);
  private static readonly MAX_VALID_DURATION: number = 5 * 365;

  constructor(
    @Optional() @Self() public readonly ngControl: NgControl,
    private readonly changeDetector: ChangeDetectorRef
  ) {
    if (this.ngControl !== null) {
      this.ngControl.valueAccessor = this;
    }

    if (!isNullOrUndefined(this.limitations)) {
      this.limitations = clearDuration(this.limitations);
    }
    if (!isNullOrUndefined(this.innerLimitations)) {
      this.innerLimitations = clearDuration(this.innerLimitations);
    }
  }

  public registerOnChange(onChangeFunction: (duration: Duration) => void): void {
    this.durationSelector.valueChanges
      .pipe(
        notNil(),
        filter(() => this.durationSelector.valid)
      )
      .subscribe((value: SatDatepickerRangeValue<Date>) => {
        this.changeDetector.markForCheck();
        onChangeFunction({
          start: value.begin,
          end: value.end
        });
      });
  }

  public registerOnTouched(_: Function): void {
    // Not implemented
  }

  public ngOnInit(): void {
    this.durationSelector.setValidators(this.localValidator);
    this.durationSelector.updateValueAndValidity();
  }

  public setDisabledState(isDisabled: boolean): void {
    if (isDisabled) {
      this.durationSelector.disable();
    } else {
      this.durationSelector.enable();
    }
  }

  public writeValue(value: Duration): void {
    this.setValue(value);
  }

  public filterDays = (date: Date): boolean => {
    const isOuterInvalid: boolean =
      !isNullOrUndefined(this.limitations) &&
      (isBefore(date, this.limitations.start) || isAfter(date, this.limitations.end));

    const isInnerInvalid: boolean =
      !isNullOrUndefined(this.innerLimitations) && this.isInnerLimitationInvalid(date, this.innerLimitations);

    return !isOuterInvalid && !isInnerInvalid;
  };

  private readonly localValidator: ValidatorFn = (control: AbstractControl): ValidationErrors | null => {
    return DurationSelectorComponent.getDurationErrors(control.value);
  };

  private setValue(value: Duration): void {
    if (!isNullOrUndefined(value)) {
      this.durationSelector.setValue({
        begin: value.start,
        end: value.end
      });
      return;
    }
    this.durationSelector.setValue(null);
  }

  private isInnerLimitationInvalid(date: Date, innerLimitations: Duration): boolean {
    const isInnerLimatationStartAndEndOnSameDay: boolean = isSameDay(
      this.innerLimitations.start,
      this.innerLimitations.end
    );
    const oneDayAfterInnerLimitationStart: Date = addDays(innerLimitations.start, 1);
    const oneDayBeforeInnerLimitationEnd: Date = addDays(innerLimitations.end, -1);
    const isNotInInnerLimitationRange: boolean = isAfter(
      oneDayAfterInnerLimitationStart,
      oneDayBeforeInnerLimitationEnd
    );
    const isDateWithinInnerLimitationRange: boolean =
      !isNotInInnerLimitationRange &&
      isWithinRange(date, oneDayAfterInnerLimitationStart, oneDayBeforeInnerLimitationEnd);

    return !isInnerLimatationStartAndEndOnSameDay && isDateWithinInnerLimitationRange;
  }

  private static getDurationErrors(currentDuration: SatDatepickerRangeValue<Date>): ValidationErrors | null {
    if (isNullOrUndefined(currentDuration)) {
      return { noValue: true };
    }

    const isBeginLessEnd: boolean =
      isBefore(currentDuration.begin, currentDuration.end) || isSameDay(currentDuration.begin, currentDuration.end);

    if (!isBeginLessEnd) {
      return { invalid: true };
    }

    const isDurationLessMaxValidDuration: boolean =
      Math.abs(differenceInCalendarDays(currentDuration.begin, currentDuration.end)) <
      DurationSelectorComponent.MAX_VALID_DURATION;

    if (!isDurationLessMaxValidDuration) {
      return { maxValidDuration: true };
    }

    return null;
  }
}
