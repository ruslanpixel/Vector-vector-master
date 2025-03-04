import { HttpErrorResponse } from '@angular/common/http';
import { ChangeDetectionStrategy, Component, Input, OnChanges, OnInit } from '@angular/core';
import { MatDialog } from '@angular/material/dialog';
import { DAY_IN_MS_CONST } from '@app/constants';
import {
  CalendarDayModel,
  CalendarSchemeDayModel,
  CalendarSchemeModel,
  ExCalendarDayModel,
  PermissionName,
  PermissionType
} from '@app/declarations';
import { EditCalendarSchemeDayComponent } from '@app/dialogs/edit-calendar-scheme-day/edit-calendar-scheme-day.component';
import { dateClearTime, filterTruthy, getPermissionString, isNullOrUndefined } from '@app/functions';
import { AlertService, CalendarRequestsService } from '@app/services';
import { CurrentUserState } from '@app/stores';
import { Store } from '@ngxs/store';
import { isSameDay } from 'date-fns';
import { Observable } from 'rxjs';
import { filter, switchMap } from 'rxjs/operators';

@Component({
  selector: 'app-work-schedule',
  templateUrl: './work-schedule.component.html',
  styleUrls: ['./work-schedule.component.scss'],
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class WorkScheduleComponent implements OnChanges, OnInit {
  @Input() public calendarScheme: CalendarSchemeModel;
  @Input() public daysCount: number;
  @Input() public rangeStart: Date;
  @Input() public rangeEnd: Date;
  @Input() public specialDatesOnly: boolean;

  public specialDates: ExCalendarDayModel[] = [];
  public datesToShow: (Date | undefined)[] = [];
  public schemeWeekends: number[];
  public tableTitles: string[] = ['Понедельник', 'Вторник', 'Среда', 'Четверг', 'Пятница', 'Суббота', 'Воскресенье'];

  constructor(
    private readonly _matDialog: MatDialog,
    private readonly _calendarRequestsService: CalendarRequestsService,
    private readonly _alertService: AlertService,
    private readonly store: Store
  ) {}

  public ngOnChanges(): void {
    this._rebuildDatesTable();
  }

  public ngOnInit(): void {
    this._getSpecialDates();
  }

  public isWeekend(date: Date): boolean {
    const dayOfWeek: number = new Date(date).getDay();
    return this.schemeWeekends.includes(dayOfWeek);
  }

  public getSpecialDate(date: Date): CalendarDayModel | undefined {
    if (isNullOrUndefined(this.specialDates)) {
      return undefined;
    }
    return this.specialDates.find((specialDate: CalendarDayModel) => {
      return (
        !isNullOrUndefined(specialDate.date) &&
        !isNullOrUndefined(date) &&
        new Date(dateClearTime(specialDate.date)).valueOf() === new Date(dateClearTime(date)).valueOf()
      );
    });
  }

  public isArrayOfUndefined(): boolean {
    if (this.datesToShow === undefined) {
      return undefined;
    }
    return this.datesToShow.filter(dateToShow => !Object.is(dateToShow, undefined)).length === 0;
  }

  public openSchemeDayEditDialog(date: Date, specialDate: CalendarDayModel, isWeekend: boolean): void {
    const hasCalendarEditPermission$: Observable<boolean> = this.store.select(
      CurrentUserState.hasTargetPermission(getPermissionString(PermissionName.Calendar, PermissionType.Edit))
    );

    hasCalendarEditPermission$
      .pipe(
        filterTruthy(),
        switchMap(() =>
          this._matDialog
            .open(EditCalendarSchemeDayComponent, {
              data: {
                date,
                specialDate,
                isWeekend
              }
            })
            .afterClosed()
        ),
        filter((result: ExCalendarDayModel) => result !== undefined)
      )
      .subscribe((result: ExCalendarDayModel) => {
        this._updateSpecialDate(result);
      });
  }

  private _getSpecialDates(): void {
    this._calendarRequestsService.getExSpecialDates().subscribe(
      (response: ExCalendarDayModel[]) => {
        this.specialDates = response;
        this._rebuildDatesTable();
      },
      (error: HttpErrorResponse) => {
        this._alertService.error(error.message, error.status);
      }
    );
  }

  private _rebuildDatesTable(): void {
    if (this.specialDates === undefined) {
      return;
    }
    this.specialDates = this._clearSpecialDatesTime(this.specialDates);
    const datesArray: Date[] = this.createDateArray(this.rangeStart, this.daysCount);
    const filteredDates: Date[] = this.specialDatesOnly ? this.filterBySpecialDates(datesArray) : datesArray;
    const noEmptyWeeks: Date[] = this.specialDatesOnly ? this._cleanUpEmptyLines(filteredDates) : filteredDates;
    const arryWithOffset: Date[] = this._addLeftOffset(noEmptyWeeks);
    this.datesToShow = arryWithOffset;
    this.schemeWeekends = this._getWeekends(this.calendarScheme);
  }

  private _updateSpecialDate(exSpecialDay: ExCalendarDayModel): void {
    this._calendarRequestsService.postExSpecialDates(exSpecialDay).subscribe(
      () => {
        const changedDateIndex: number = this.specialDates.findIndex(specialDate =>
          isSameDay(specialDate.date, exSpecialDay.date)
        );
        if (changedDateIndex > -1) {
          this.specialDates[changedDateIndex] = exSpecialDay;
        } else {
          this.specialDates.push(exSpecialDay);
        }
        this._rebuildDatesTable();
        this._alertService.success(`Информация сохранена`);
      },
      (error: HttpErrorResponse) => {
        this._alertService.error(error.message, error.status);
      }
    );
  }

  private filterBySpecialDates(unfilteredDates: Date[]): Date[] {
    return unfilteredDates.map((innerDate: Date) => {
      const dateIsSpecial: boolean = this.specialDates.some((specialDate: ExCalendarDayModel) => {
        return isSameDay(specialDate.date, innerDate);
      });
      return dateIsSpecial ? innerDate : undefined;
    });
  }

  private createDateArray(rangeStart: Date, daysCount: number): Date[] {
    if (isNullOrUndefined(rangeStart)) {
      return undefined;
    }
    return new Array(daysCount).fill(rangeStart).map((innerDate: Date, index: number): Date | undefined => {
      return new Date(innerDate.valueOf() + index * DAY_IN_MS_CONST);
    });
  }

  private _addLeftOffset(dateArray: Date[]): (Date | undefined)[] {
    if (isNullOrUndefined(dateArray) || dateArray.length === 0) {
      return [];
    }
    const firstDefinedElementIndex: number = dateArray.findIndex(innerDate => innerDate !== undefined);
    const cleanedArray: Date[] = firstDefinedElementIndex !== 0 ? dateArray.slice(firstDefinedElementIndex) : dateArray;
    const firstElement: Date = cleanedArray[0];
    const firstElementDay: number = firstElement.getDay();
    const offsetElementsCount: number = firstElementDay === 0 ? 6 : firstElementDay - 1;
    return Array.prototype.concat(new Array(offsetElementsCount).fill(undefined), cleanedArray);
  }

  private _getWeekends(calendarScheme: CalendarSchemeModel): number[] {
    if (isNullOrUndefined(calendarScheme)) {
      return [];
    }
    return calendarScheme.days
      .filter((day: CalendarSchemeDayModel) => {
        return day.isWeekend;
      })
      .map((day: CalendarSchemeDayModel) => {
        return day.key;
      });
  }

  private _clearSpecialDatesTime(specialDates: ExCalendarDayModel[]): ExCalendarDayModel[] {
    if (isNullOrUndefined(specialDates)) {
      return undefined;
    }
    return specialDates.map(
      (specialDate: ExCalendarDayModel): ExCalendarDayModel => {
        const resultDate: Date = new Date(specialDate.date);
        resultDate.setHours(0, 0, 0, 0);
        return {
          ...specialDate,
          date: resultDate
        };
      }
    );
  }

  private _cleanUpEmptyLines(datesArray: Date[]): Date[] {
    return Array.prototype.concat(
      ...new Array(Math.ceil(datesArray.length / 7))
        .fill(undefined)
        .map((_: Date[], index: number): Date[] => {
          return datesArray.slice(index * 7, index * 7 + 7);
        })
        .filter((innerArray: Date[]) => {
          return innerArray.some((date: Date) => {
            return date !== undefined;
          });
        })
    );
  }
}
