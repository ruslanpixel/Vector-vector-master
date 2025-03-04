import { Component, Inject, OnDestroy } from '@angular/core';
import { AbstractControl, FormBuilder, FormGroup, Validators } from '@angular/forms';
import { MAT_DIALOG_DATA, MatDialogRef } from '@angular/material/dialog';
import { ExCalendarDayModel } from '@app/declarations';
import { combineLatest, Subject } from 'rxjs';
import { distinctUntilChanged, map, startWith, takeUntil } from 'rxjs/operators';

interface FormData {
  isHoliday: boolean;
  isWeekend: boolean;
  isShortDay: boolean;
  shortDayHours: number;
  description: string;
}

@Component({
  selector: 'app-edit-calendar-scheme-day',
  templateUrl: './edit-calendar-scheme-day.component.html',
  styleUrls: ['./edit-calendar-scheme-day.component.scss']
})
export class EditCalendarSchemeDayComponent implements OnDestroy {
  public readonly defaultShortDayHours: number = 7;
  public readonly minShortDayHours: number = 1;
  public readonly maxShortDayHours: number = 12;
  public calendarSchemeDayForm: FormGroup;

  private readonly unsubscribe$: Subject<void> = new Subject<void>();
  private isShortDayControl: AbstractControl;
  private isHolidayControl: AbstractControl;
  private isWeekendControl: AbstractControl;
  private shortDayHoursControl: AbstractControl;

  constructor(
    @Inject(MAT_DIALOG_DATA) public readonly data: { date: Date; specialDate: ExCalendarDayModel; isWeekend: boolean },
    private readonly matDialogRef: MatDialogRef<EditCalendarSchemeDayComponent>,
    private readonly formBuilder: FormBuilder
  ) {
    this.initForm();
    this.setFormState();
    this.detectFormStateChanges();
  }

  public ngOnDestroy(): void {
    this.unsubscribe$.next();
    this.unsubscribe$.complete();
  }

  public closeDialog(): void {
    this.matDialogRef.close();
  }

  public handleUpdatedData(): ExCalendarDayModel {
    if (this.calendarSchemeDayForm.invalid) {
      return undefined;
    }

    const formValue: FormData = this.calendarSchemeDayForm.value as FormData;

    return {
      date: this.data.date,
      isHoliday: Boolean(formValue.isHoliday),
      isWeekend: Boolean(formValue.isWeekend),
      description: formValue.description,
      shortDayHours: formValue.isShortDay ? formValue.shortDayHours : null
    };
  }

  private initForm(): void {
    const specialDateIsNotUndefined: boolean = this.data.specialDate !== undefined;

    const isHolidayDefaultValue: boolean = specialDateIsNotUndefined ? this.data.specialDate.isHoliday : false;
    const isWeekendDefaultValue: boolean = specialDateIsNotUndefined
      ? this.data.specialDate.isWeekend
      : this.data.isWeekend;

    const isShortDayDefaultValue: boolean = specialDateIsNotUndefined && this.data.specialDate.shortDayHours !== null;
    const shortDayHoursDefaultValue: number = isShortDayDefaultValue
      ? this.data.specialDate.shortDayHours
      : this.defaultShortDayHours;

    const descriptionDefaultValue: string = specialDateIsNotUndefined ? this.data.specialDate.description : '';

    this.calendarSchemeDayForm = this.formBuilder.group({
      isHoliday: [isHolidayDefaultValue],
      isWeekend: [isWeekendDefaultValue],
      isShortDay: [isShortDayDefaultValue],
      shortDayHours: [
        shortDayHoursDefaultValue,
        [Validators.min(this.minShortDayHours), Validators.max(this.maxShortDayHours)]
      ],
      description: [descriptionDefaultValue, [Validators.required]]
    });

    this.isShortDayControl = this.calendarSchemeDayForm.get('isShortDay');
    this.isHolidayControl = this.calendarSchemeDayForm.get('isHoliday');
    this.isWeekendControl = this.calendarSchemeDayForm.get('isWeekend');
    this.shortDayHoursControl = this.calendarSchemeDayForm.get('shortDayHours');
  }

  private setFormState(): void {
    if (this.isHolidayControl.value || this.isWeekendControl.value) {
      this.isShortDayControl.disable();
    }

    if (this.isShortDayControl.value) {
      this.isHolidayControl.disable();
      this.isWeekendControl.disable();
      return;
    }
    this.shortDayHoursControl.disable();
  }

  private detectFormStateChanges(): void {
    this.isShortDayControl.valueChanges
      .pipe(takeUntil(this.unsubscribe$), distinctUntilChanged())
      .subscribe((isShortDay: boolean) => {
        if (isShortDay) {
          this.isHolidayControl.disable();
          this.isWeekendControl.disable();
          this.shortDayHoursControl.enable();
          this.shortDayHoursControl.setValue(this.shortDayHoursControl.value);
          return;
        }
        this.isHolidayControl.enable();
        this.isWeekendControl.enable();
        this.shortDayHoursControl.disable();
      });

    combineLatest([
      this.isWeekendControl.valueChanges.pipe(startWith(this.isWeekendControl.value)),
      this.isHolidayControl.valueChanges.pipe(startWith(this.isHolidayControl.value))
    ])
      .pipe(
        takeUntil(this.unsubscribe$),
        map(([isWeekend, isHoliday]: [boolean, boolean]) => isWeekend || isHoliday),
        distinctUntilChanged()
      )
      .subscribe((isShortDay: boolean) => {
        if (isShortDay) {
          this.isShortDayControl.disable();
          return;
        }
        this.isShortDayControl.enable();
      });
  }
}
