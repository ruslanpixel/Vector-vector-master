import { Injectable } from '@angular/core';
import { CalendarSchemeModel, Duration, ExCalendarDayModel } from '@app/declarations';
import { isNullOrUndefined } from '@app/functions/is-null-or-undefined.function';
import { CalendarRequestsService } from '@app/services/requests';
import { eachDay, getDay, isSameDay } from 'date-fns';
import { combineLatest, from, Observable } from 'rxjs';
import { filter, first, map, reduce, shareReplay, switchMap } from 'rxjs/operators';

@Injectable({
  providedIn: 'root'
})
export class CalendarService {
  public maxWorkingHoursPerDay: number = 12;

  private readonly calendarScheme$: Observable<CalendarSchemeModel>;
  private readonly exSpecialDates$: Observable<ExCalendarDayModel[]>;

  constructor(private readonly calendarRequestsService: CalendarRequestsService) {
    this.exSpecialDates$ = this.calendarRequestsService.getExSpecialDates().pipe(shareReplay(1));
    this.calendarScheme$ = this.calendarRequestsService.getScheme().pipe(shareReplay(1));
  }

  public isHoliday(date: Date): Observable<boolean> {
    const weekDayNumber: number = getDay(date);
    return combineLatest([this.calendarScheme$, this.exSpecialDates$]).pipe(
      map(([scheme, exSpecialDates]) => {
        const exSpecialDate: ExCalendarDayModel = exSpecialDates.find(value => isSameDay(value.date, date));

        const isNormalCalendarOffDay: boolean =
          isNullOrUndefined(exSpecialDate) && scheme.days[weekDayNumber].isWeekend;
        const isSpecialCalendarOffDay: boolean =
          !isNullOrUndefined(exSpecialDate) && (exSpecialDate.isHoliday || exSpecialDate.isWeekend);
        return isNormalCalendarOffDay || isSpecialCalendarOffDay;
      })
    );
  }

  public getWorkingHours(): Observable<number> {
    return this.calendarScheme$.pipe(map(scheme => scheme.workingHours));
  }

  public getWorkingHoursForDay(day: Date): Observable<number> {
    return combineLatest([this.getWorkingHours(), this.exSpecialDates$]).pipe(
      first(),
      map(([defaultWorkingHours, specialDays]: [number, ExCalendarDayModel[]]) => {
        const shortDay: ExCalendarDayModel = specialDays.find(
          specialDay => isSameDay(day, specialDay.date) && specialDay.shortDayHours !== null
        );
        return !isNullOrUndefined(shortDay) ? shortDay.shortDayHours : defaultWorkingHours;
      })
    );
  }

  public getWorkingHoursForDuration(duration: Duration): Observable<number> {
    const days: Date[] = eachDay(duration.start, duration.end);
    const holidaysRequests$: Observable<[boolean, number]>[] = days.map((day: Date) =>
      combineLatest([this.isHoliday(day), this.getWorkingHoursForDay(day)])
    );
    return combineLatest(holidaysRequests$).pipe(
      switchMap(holidayResponses => from(holidayResponses)),
      filter(([isHoliday, _]) => !isHoliday),
      map(([_, workingHours]) => workingHours),
      reduce((durationHours, workingHours) => durationHours + workingHours, 0)
    );
  }
}
