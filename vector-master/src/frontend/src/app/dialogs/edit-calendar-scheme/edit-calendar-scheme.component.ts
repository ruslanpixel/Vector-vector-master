import { Component, Inject, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { MAT_DIALOG_DATA, MatDialogRef } from '@angular/material/dialog';
import { WORKING_HOURS_CONST } from '@app/constants';
import { CalendarSchemeDayModel, CalendarSchemeModel } from '@app/declarations';
import { isNullOrUndefined } from '@app/functions/is-null-or-undefined.function';
import { maxValueValidator, minValueValidator } from '@app/functions/validators';

@Component({
  selector: 'app-edit-calendar-scheme',
  templateUrl: './edit-calendar-scheme.component.html',
  styleUrls: ['./edit-calendar-scheme.component.scss']
})
export class EditCalendarSchemeComponent implements OnInit {
  public calendarSchemeForm: FormGroup;
  public workingHoursRange: { min: number; max: number } = {
    min: WORKING_HOURS_CONST.min,
    max: WORKING_HOURS_CONST.max
  };

  constructor(
    @Inject(MAT_DIALOG_DATA) public data: CalendarSchemeModel,
    private readonly _matDialogRef: MatDialogRef<EditCalendarSchemeComponent>,
    private readonly _formBuilder: FormBuilder
  ) {}

  public ngOnInit(): void {
    this._initializeForm();
  }

  public closeDialog(): void {
    this._matDialogRef.close();
  }

  public extractResultScheme(): CalendarSchemeModel {
    if (this.calendarSchemeForm.untouched) {
      return undefined;
    }
    return {
      days: Object.keys(this.calendarSchemeForm.value as { [controlName: string]: boolean | number })
        .map(
          (controlName: string, day: number): CalendarSchemeDayModel => {
            if (controlName === 'workingHours') {
              return undefined;
            }
            return {
              key: day,
              isWeekend:
                (this.calendarSchemeForm.value as { [controlName: string]: boolean | number })[controlName] === false
            };
          }
        )
        .filter((day: CalendarSchemeDayModel) => {
          return !Object.is(day, undefined);
        }),
      workingHours: (this.calendarSchemeForm.value as { [controlName: string]: boolean | number })
        .workingHours as number
    };
  }

  private _initializeForm(): void {
    this.calendarSchemeForm = this._formBuilder.group({
      1: [this._isDayChecked(1)],
      2: [this._isDayChecked(2)],
      3: [this._isDayChecked(3)],
      4: [this._isDayChecked(4)],
      5: [this._isDayChecked(5)],
      6: [this._isDayChecked(6)],
      0: [this._isDayChecked(0)],
      workingHours: [
        this.data !== null && this.data.workingHours !== null ? this.data.workingHours : 8,
        [
          Validators.required,
          minValueValidator(this.workingHoursRange.min),
          maxValueValidator(this.workingHoursRange.max)
        ]
      ]
    });
  }

  private _isDayChecked(dayNumber: 0 | 1 | 2 | 3 | 4 | 5 | 6): boolean {
    if (isNullOrUndefined(this.data)) {
      return false;
    }
    return this.data.days[dayNumber] !== null ? !this.data.days[dayNumber].isWeekend : false;
  }
}
