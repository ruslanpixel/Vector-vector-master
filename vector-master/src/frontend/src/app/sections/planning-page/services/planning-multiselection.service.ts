import { DOCUMENT } from '@angular/common';
import { Inject, Injectable, Renderer2 } from '@angular/core';
import { MultiselectionServiceBase } from '@app/declarations/classes/abstract/multiselection-service-base.abstract';
import { dateClearTime, isNullOrUndefined } from '@app/functions';
import { CalendarService } from '@app/services';
import { addDays, differenceInCalendarDays, isBefore, isSameDay } from 'date-fns';
import { combineLatest, from, Observable, of, range } from 'rxjs';
import { map, switchMap, toArray } from 'rxjs/operators';

interface SelectedDay {
  date: Date;
  isDayOff: boolean;
}

@Injectable()
export class PlanningMultiselectionService extends MultiselectionServiceBase<Date> {
  public currentRowId: string;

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
      map((selectedDates: SelectedDay[]) =>
        selectedDates.reduce((dates: Date[], selectedDay: SelectedDay) => {
          if (selectedDay.isDayOff === selectedDates[0].isDayOff) {
            dates.push(dateClearTime(selectedDay.date));
          }
          return dates;
        }, [])
      )
    );
  }

  protected listenMouseDown(event: MouseEvent): void {
    if (PlanningMultiselectionService.isHTMLElement(event.target) && event.target.classList.contains('comments-icon')) {
      return;
    }
    super.listenMouseDown(event);
  }

  public select(rangeItem: Date, rowId: string = null): void {
    if (!isNullOrUndefined(this.currentRowId) && rowId !== this.currentRowId) {
      return;
    }
    this.currentRowId = rowId;
    super.select(rangeItem);
  }

  public clearSelected(): void {
    super.clearSelected();
    this.currentRowId = null;
  }

  public isSelected(rowId: string, date: Date): Observable<boolean> {
    return this.range$.pipe(
      map((selectedDates: Date[]) =>
        selectedDates.some((selectedDate: Date) => isSameDay(selectedDate, date) && this.currentRowId === rowId)
      )
    );
  }

  private static isHTMLElement(eventTarget: EventTarget): eventTarget is HTMLElement {
    return !isNullOrUndefined(eventTarget['classList']);
  }
}
