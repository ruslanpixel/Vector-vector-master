import { HttpErrorResponse } from '@angular/common/http';
import { ChangeDetectionStrategy, ChangeDetectorRef, Component, OnDestroy, OnInit } from '@angular/core';
import { FormControl } from '@angular/forms';
import { MatDialog } from '@angular/material/dialog';
import { ActivatedRoute, Router } from '@angular/router';
import { DAY_IN_MS_CONST } from '@app/constants/day-in-ms.const';
import { CalendarSchemeModel, Duration } from '@app/declarations';
import { EditCalendarSchemeComponent } from '@app/dialogs/edit-calendar-scheme/edit-calendar-scheme.component';
import { isNullOrUndefined } from '@app/functions/is-null-or-undefined.function';
import { durationValidator } from '@app/functions/validators/duration.valudator';
import { AlertService, CalendarRequestsService } from '@app/services';
import { addWeeks, endOfToday, startOfToday } from 'date-fns';
import moment from 'moment';
import { Subscription } from 'rxjs';
import { debounceTime, filter } from 'rxjs/operators';

@Component({
  selector: 'app-admin-panel-schedule-page',
  templateUrl: './admin-panel-schedule-page.component.html',
  styleUrls: ['./admin-panel-schedule-page.component.scss'],
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class AdminPanelSchedulePageComponent implements OnInit, OnDestroy {
  public calendarScheme: CalendarSchemeModel;
  public selectedDuration: Duration;
  public durationControl: FormControl = new FormControl();
  public specialDatesOnly: FormControl = new FormControl(false);
  public get rangeStartDate(): Date {
    return this._rangeStartValue;
  }
  public set rangeStartDate(newValue: Date) {
    if (!moment(newValue).isValid() || newValue.valueOf() === this._rangeStartValue.valueOf()) {
      return;
    }
    this._rangeStartValue = newValue;
    this._updateRoute({
      [this._queryRangeStartName]: newValue.valueOf().toString(),
      [this._queryRangeEndName]: this.rangeEndDate.valueOf().toString()
    });
    this._saveRangeAtStorage();
  }
  public get rangeEndDate(): Date {
    return this._rangeEndValue;
  }
  public set rangeEndDate(newValue: Date) {
    if (!moment(newValue).isValid() || newValue.valueOf() === this._rangeEndValue.valueOf()) {
      return;
    }
    this._rangeEndValue = newValue;
    this._updateRoute({
      [this._queryRangeStartName]: this.rangeStartDate.valueOf().toString(),
      [this._queryRangeEndName]: newValue.valueOf().toString()
    });
    this._saveRangeAtStorage();
  }
  public daysCount: number = 8;

  private readonly _subscription: Subscription = new Subscription();
  private readonly _queryRangeStartName: string = 'from';
  private readonly _queryRangeEndName: string = 'to';
  private _rangeStartValue: Date = moment().toDate();
  private _rangeEndValue: Date = moment().add(14, 'd').toDate();

  constructor(
    private readonly _matDialog: MatDialog,
    private readonly _calendarRequestsService: CalendarRequestsService,
    private readonly _router: Router,
    private readonly _activatedRoute: ActivatedRoute,
    private readonly _alertService: AlertService,
    private readonly changeDetectoreRef: ChangeDetectorRef
  ) {}

  public ngOnInit(): void {
    if (Object.keys(this._activatedRoute.snapshot.params).length === 0) {
      this._insertRangeFromStorage();
    }
    this.selectedDuration = {
      start: !isNullOrUndefined(this.rangeStartDate) ? this.rangeStartDate : startOfToday(),
      end: !isNullOrUndefined(this.rangeEndDate) ? this.rangeEndDate : addWeeks(endOfToday(), 2)
    };
    this.setDaysCountFromDuration({ start: this.rangeStartDate, end: this.rangeEndDate });

    this.durationControl.setValue(this.selectedDuration);
    this.durationControl.setValidators(durationValidator());
    this.durationControl.valueChanges
      .pipe(
        debounceTime(300),
        filter(() => isNullOrUndefined(this.durationControl.errors))
      )
      .subscribe((duration: Duration) => {
        this.rangeStartDate = duration.start;
        this.rangeEndDate = duration.end;
        this.setDaysCountFromDuration(duration);
      });

    this._getScheme();
    this._subscribeOnQueryParams();
  }

  public ngOnDestroy(): void {
    this._subscription.unsubscribe();
  }

  public setDaysCount(value: number): void {
    this.daysCount = value;
    this.changeDetectoreRef.markForCheck();
  }

  public openSchemeEditDialog(): void {
    this._matDialog
      .open(EditCalendarSchemeComponent, {
        data: this.calendarScheme
      })
      .afterClosed()
      .pipe(filter((result: CalendarSchemeModel) => result !== undefined))
      .subscribe((result: CalendarSchemeModel) => {
        this._updateScheme(result);
      });
  }

  private _getScheme(): void {
    this._calendarRequestsService.getScheme().subscribe(
      (response: CalendarSchemeModel) => {
        this.calendarScheme = response;
      },
      (error: HttpErrorResponse) => {
        this._alertService.error(error.message, error.status);
      }
    );
  }

  private _updateScheme(scheme: CalendarSchemeModel): void {
    this._calendarRequestsService.postScheme(scheme).subscribe(
      () => {
        this.calendarScheme = scheme;
        this._alertService.success('Схема обновлена');
      },
      (error: HttpErrorResponse) => {
        this._alertService.error(error.message, error.status);
      }
    );
  }

  private _subscribeOnQueryParams(): void {
    this._subscription.add(
      this._activatedRoute.queryParams.subscribe((response: { [key: string]: string }) => {
        if (Object.keys(response).length === 0) {
          this._insertRangeFromStorage();
          return;
        }
        this.rangeStartDate =
          response[this._queryRangeStartName] !== undefined ||
          Number.parseInt(response[this._queryRangeStartName], 10) === this.rangeStartDate.valueOf()
            ? new Date(+response[this._queryRangeStartName])
            : moment().toDate();
        this.rangeEndDate =
          response[this._queryRangeEndName] !== undefined ||
          Number.parseInt(response[this._queryRangeEndName], 10) === this.rangeEndDate.valueOf()
            ? new Date(+response[this._queryRangeEndName])
            : moment().add(14, 'd').toDate();
      })
    );
  }

  private _updateRoute(queryParams: { [key: string]: string }): void {
    this._router.navigate(['.'], {
      relativeTo: this._activatedRoute,
      queryParams
    });
  }

  private _saveRangeAtStorage(): void {
    sessionStorage.setItem(`range_${this._queryRangeStartName}`, this.rangeStartDate.valueOf().toString());
    sessionStorage.setItem(`range_${this._queryRangeEndName}`, this.rangeEndDate.valueOf().toString());
  }

  private _insertRangeFromStorage(): void {
    const hostedStartValue: string = sessionStorage.getItem(`range_${this._queryRangeStartName}`);
    const hostedEndValue: string = sessionStorage.getItem(`range_${this._queryRangeEndName}`);
    if (hostedStartValue === undefined || hostedEndValue === undefined) {
      return;
    }
    this.rangeStartDate = new Date(Number.parseInt(hostedStartValue, 10));
    this.rangeEndDate = new Date(Number.parseInt(hostedEndValue, 10));
  }

  private setDaysCountFromDuration(duration: Duration): void {
    const startMs: number = duration.start.valueOf();
    const endMs: number = duration.end.valueOf();
    this.setDaysCount(Math.ceil((endMs - startMs) / DAY_IN_MS_CONST) + 1);
  }
}
