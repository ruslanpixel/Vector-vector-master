import { DOCUMENT } from '@angular/common';
import { Inject, Injectable, Renderer2 } from '@angular/core';
import { MultiselectionServiceBase } from '@app/declarations/classes/abstract';
import { dateClearTime } from '@app/functions';
import { CalendarService } from '@app/services';
import { addDays, differenceInCalendarDays, differenceInDays, isBefore, isSameDay } from 'date-fns';
import { BehaviorSubject, combineLatest, from, Observable, of, range } from 'rxjs';
import { map, switchMap, toArray, withLatestFrom } from 'rxjs/operators';

interface SelectedDay {
  date: Date;
  isDayOff: boolean;
}

@Injectable()
export class TaskDetailDatesMultiselectionService extends MultiselectionServiceBase<Date> {
  public readonly daysOffsetList$: BehaviorSubject<number[]> = new BehaviorSubject([]);

  constructor(
    protected readonly renderer: Renderer2,
    @Inject(DOCUMENT) protected readonly document: Document,
    private readonly calendarService: CalendarService
  ) {
    super(renderer, document);
  }

  protected generateRange(startDate: Date, endDate: Date): Observable<Date[]> {
    if (isBefore(endDate, startDate)) {
      const inputStartDate: Date = startDate;
      startDate = endDate;
      endDate = inputStartDate;
    }
    const durationInDays: number = differenceInCalendarDays(endDate, startDate) + 1;
    return range(0, durationInDays).pipe(
      map((dayNumber: number) => addDays(startDate, dayNumber)),
      map((date: Date) => combineLatest([of(date), this.calendarService.isHoliday(date)])),
      toArray(),
      switchMap((requests: Observable<[Date, boolean]>[]) => combineLatest(requests)),
      switchMap((requestsResults: [Date, boolean][]) => from(requestsResults)),
      map(([date, isDayOff]) => ({
        date,
        isDayOff
      })),
      toArray(),
      withLatestFrom(this.daysOffsetList$),
      map(([selectedDates, daysOffsetList]: [SelectedDay[], number[]]) =>
        selectedDates.reduce((dates: Date[], selectedDay: SelectedDay) => {
          const now: Date = dateClearTime(new Date());
          const nextDay: Date = addDays(now, 1);
          const daysOffset: number = differenceInDays(selectedDay.date, now);

          if (
            selectedDay.isDayOff === selectedDates[0].isDayOff &&
            daysOffsetList.includes(daysOffset) &&
            isBefore(selectedDay.date, nextDay)
          ) {
            dates.push(dateClearTime(selectedDay.date));
          }
          return dates;
        }, [])
      )
    );
  }

  public isSelected(date: Date): Observable<boolean> {
    return this.range$.pipe(
      map((selectedDates: Date[]) => selectedDates.some((selectedDate: Date) => isSameDay(selectedDate, date)))
    );
  }
}
