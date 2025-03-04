import { ElementRef, Input, OnInit } from '@angular/core';
import { PlanningPageMode } from '@app/declarations';
import { Duration, PlanningCellData, PlanningRowData, PlanningTimeRow } from '@app/declarations/interfaces';
import { filterNotNil } from '@app/functions';
import { PlanningMultiselectionService } from '@app/sections/planning-page/services/planning-multiselection.service';
import { PlanningRowsService } from '@app/sections/planning-page/services/planning-rows.service';
import { PlanningTimeService } from '@app/sections/planning-page/services/planning-time.service';
import { isSameDay, isWithinRange } from 'date-fns';
import { combineLatest, Observable } from 'rxjs';
import { map } from 'rxjs/operators';

import { SelectableItem } from './selectable-item.abstract';

export abstract class PlanningCalendarCellBase<RowDataT extends { duration: Duration }> extends SelectableItem<Date>
  implements OnInit {
  @Input() public rowId: string;
  @Input() public columnIndex: number;

  public row$: Observable<PlanningRowData<RowDataT>>;
  public timeRow$: Observable<PlanningTimeRow>;
  public data$: Observable<RowDataT>;
  public value$: Observable<PlanningCellData>;

  public readonly planningPageMode: typeof PlanningPageMode = PlanningPageMode;
  public readonly mode$: Observable<PlanningPageMode> = this.planningRowsService.mode$;

  constructor(
    protected readonly planningMultiselectionService: PlanningMultiselectionService,
    protected readonly elementRef: ElementRef<HTMLElement>,
    protected readonly planningRowsService: PlanningRowsService,
    protected readonly planningTimeService: PlanningTimeService
  ) {
    super(planningMultiselectionService, elementRef);
  }

  protected abstract select(): void;

  protected abstract selectionCompleteHandler(range: Date[]): void;

  public ngOnInit(): void {
    this.row$ = this.planningRowsService.planningRowsMap$.pipe(
      map((planningRowsMap: Map<string, PlanningRowData<RowDataT>>) => planningRowsMap.get(this.rowId))
    );

    this.data$ = this.row$.pipe(
      filterNotNil(),
      map((row: PlanningRowData<RowDataT>) => row.data)
    );

    this.timeRow$ = this.planningTimeService.highlightedTimeRows$.pipe(
      map((planningRowsMap: Map<string, PlanningTimeRow>) => planningRowsMap.get(this.rowId)),
      filterNotNil()
    );
    this.value$ = combineLatest([this.timeRow$, this.data$]).pipe(
      map(([row, data]: [PlanningTimeRow, RowDataT]) => {
        const cell: PlanningCellData = row.cells[this.columnIndex];
        return {
          ...cell,
          isInTheDuration:
            isSameDay(cell.date, data.duration.start) ||
            isWithinRange(cell.date, data.duration.start, data.duration.end),
          isStartOfTheDuration: isSameDay(cell.date, data.duration.start),
          isEndOfTheDuration: isSameDay(cell.date, data.duration.end)
        };
      })
    );
  }
}
