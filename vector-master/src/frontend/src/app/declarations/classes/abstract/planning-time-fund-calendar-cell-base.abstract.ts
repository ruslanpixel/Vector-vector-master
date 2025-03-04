import { Input, OnInit } from '@angular/core';
import { PlanningTimeFundRowData } from '@app/declarations';
import { isNullOrUndefined } from '@app/functions';
import { PlanningTimeFundRowsService } from '@app/sections/planning-page/services/planning-time-fund-rows.service';
import { CalendarService } from '@app/services';
import { Observable } from 'rxjs';
import { filter, map, switchMap } from 'rxjs/operators';

export abstract class PlanningTimeFundCalendarCellBase<
  DayDataT extends { date: Date },
  RowDataT extends { dates: DayDataT[] }
> implements OnInit {
  @Input() public rowId: string;
  @Input() public columnIndex: number;

  public row$: Observable<PlanningTimeFundRowData<RowDataT>>;
  public data$: Observable<RowDataT>;
  public value$: Observable<DayDataT>;

  constructor(
    protected readonly planningTimeFundRowsService: PlanningTimeFundRowsService,
    protected readonly calendarService: CalendarService
  ) {}

  public ngOnInit(): void {
    this.row$ = this.planningTimeFundRowsService.timeFundRowsMap$.pipe(
      map((timeFundRowsMap: Map<string, PlanningTimeFundRowData<RowDataT>>) => timeFundRowsMap.get(this.rowId))
    );

    this.data$ = this.row$.pipe(
      filter((row: PlanningTimeFundRowData<RowDataT>) => !isNullOrUndefined(row)),
      map((row: PlanningTimeFundRowData<RowDataT>) => row.data)
    );

    this.value$ = this.data$.pipe(map((data: RowDataT) => data.dates[this.columnIndex]));
  }

  public isDayOff(): Observable<boolean> {
    return this.value$.pipe(switchMap((value: DayDataT) => this.calendarService.isHoliday(value.date)));
  }
}
