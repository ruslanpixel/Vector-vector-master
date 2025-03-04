import { Injectable } from '@angular/core';
import { CalendarHeaderCell, Duration } from '@app/declarations';
import { CalendarService } from '@app/services/calendar.service';
import { addDays, differenceInCalendarDays } from 'date-fns';
import { combineLatest, from, Observable, of, range } from 'rxjs';
import { first, map, shareReplay, switchMap, toArray } from 'rxjs/operators';

import { SelectedTimePeriodService } from './selected-time-period.service';

@Injectable()
export class TimeSheetHeaderService {
  public calendarHeaderCells: Observable<CalendarHeaderCell[]> = this.selectedTimePeriodService.timePeriod$.pipe(
    switchMap((duration: Duration) => this.generateCalendarHeader(duration)),
    shareReplay(1)
  );

  constructor(
    private readonly calendarService: CalendarService,
    private readonly selectedTimePeriodService: SelectedTimePeriodService
  ) {}

  public getDateByIndex(index: number): Observable<Date> {
    return this.calendarHeaderCells.pipe(
      first(),
      map((header: CalendarHeaderCell[]) => header[index].date)
    );
  }

  public getCellByIndex(index: number): Observable<CalendarHeaderCell> {
    return this.calendarHeaderCells.pipe(
      first(),
      map((header: CalendarHeaderCell[]) => header[index])
    );
  }

  private generateCalendarHeader(duration: Duration): Observable<CalendarHeaderCell[]> {
    const durationInDays: number = differenceInCalendarDays(duration.end, duration.start) + 1;
    return range(0, durationInDays).pipe(
      map((dayNumber: number) => addDays(duration.start, dayNumber)),
      map((date: Date) =>
        combineLatest([
          of(date),
          this.calendarService.getWorkingHoursForDay(date),
          this.calendarService.isHoliday(date)
        ])
      ),
      toArray(),
      switchMap((requests: Observable<[Date, number, boolean]>[]) => combineLatest(requests)),
      switchMap((requestsResults: [Date, number, boolean][]) => from(requestsResults)),
      map(([date, workingHours, isDayOff]) => ({
        date,
        isDayOff,
        workingHours
      })),
      toArray()
    );
  }
}
