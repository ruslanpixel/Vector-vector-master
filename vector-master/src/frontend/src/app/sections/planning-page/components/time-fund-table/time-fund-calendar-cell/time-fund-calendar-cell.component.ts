import { ChangeDetectionStrategy, Component, Input, ViewEncapsulation } from '@angular/core';
import { PlanningTimeFundRowData, PlanningTimeFundRowType } from '@app/declarations';
import { ICellRendererParams } from 'ag-grid-community';

@Component({
  selector: 'app-time-fund-calendar-cell',
  templateUrl: './time-fund-calendar-cell.component.html',
  styleUrls: ['./time-fund-calendar-cell.component.scss'],
  encapsulation: ViewEncapsulation.Emulated,
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class TimeFundCalendarCellComponent {
  public readonly rowType: typeof PlanningTimeFundRowType = PlanningTimeFundRowType;

  @Input() public params: ICellRendererParams;

  public get rowData(): PlanningTimeFundRowData {
    return this.params.data;
  }

  public get columnIndex(): number {
    return Number(this.params.column.getColId());
  }
}
