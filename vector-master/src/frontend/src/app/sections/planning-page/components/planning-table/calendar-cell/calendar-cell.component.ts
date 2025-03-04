import { ChangeDetectionStrategy, Component, Input, OnInit, ViewEncapsulation } from '@angular/core';
import { PlanningCellData, PlanningRowData, PlanningRowType, PlanningTimeRow } from '@app/declarations';
import { filterNotNil } from '@app/functions';
import { PlanningTimeService } from '@app/sections/planning-page/services/planning-time.service';
import { ICellRendererParams } from 'ag-grid-community';
import { Observable } from 'rxjs';
import { map } from 'rxjs/operators';

@Component({
  selector: 'app-calendar-cell',
  templateUrl: './calendar-cell.component.html',
  styleUrls: ['./calendar-cell.component.scss'],
  encapsulation: ViewEncapsulation.Emulated,
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class CalendarCellComponent implements OnInit {
  public readonly rowType: typeof PlanningRowType = PlanningRowType;

  @Input() public params: ICellRendererParams;

  public columnIndex: number;

  public rowData: PlanningRowData;
  public value$: Observable<PlanningCellData>;

  constructor(private readonly planningTimeService: PlanningTimeService) {}

  public ngOnInit(): void {
    this.columnIndex = Number(this.params.column.getColId());
    this.rowData = this.params.data;

    const row$: Observable<PlanningTimeRow> = this.planningTimeService.highlightedTimeRows$.pipe(
      map((highlightedTimeRows: Map<string, PlanningTimeRow>) => highlightedTimeRows.get(this.rowData.id))
    );
    this.value$ = row$.pipe(
      filterNotNil(),
      map((row: PlanningTimeRow) => row.cells[this.columnIndex])
    );
  }
}
