import { ChangeDetectionStrategy, Component, Input, ViewEncapsulation } from '@angular/core';
import { CalendarHeaderCell } from '@app/declarations';
import { TimeSheetHeaderService } from '@app/services';
import { ICellRendererParams } from 'ag-grid-community';
import { Observable } from 'rxjs';

@Component({
  selector: 'app-calendar-header-cell',
  templateUrl: './calendar-header-cell.component.html',
  styleUrls: ['./calendar-header-cell.component.scss'],
  encapsulation: ViewEncapsulation.Emulated,
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class CalendarHeaderCellComponent {
  @Input() public params: ICellRendererParams;

  public get columnIndex(): number {
    return Number(this.params.column.getColId());
  }

  public get day$(): Observable<CalendarHeaderCell> {
    return this.timesheetHeaderService.getCellByIndex(this.columnIndex);
  }

  constructor(private readonly timesheetHeaderService: TimeSheetHeaderService) {}
}
