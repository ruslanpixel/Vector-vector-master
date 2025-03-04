import { ChangeDetectionStrategy, Component, Input, ViewEncapsulation } from '@angular/core';
import { PlanningTimeFundRowData, PlanningTimeFundRowType } from '@app/declarations';
import { ICellRendererParams } from 'ag-grid-community';

@Component({
  selector: 'app-time-fund-legend-cell',
  templateUrl: './time-fund-legend-cell.component.html',
  styleUrls: ['./time-fund-legend-cell.component.scss'],
  encapsulation: ViewEncapsulation.Emulated,
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class TimeFundLegendCellComponent {
  public readonly rowType: typeof PlanningTimeFundRowType = PlanningTimeFundRowType;

  @Input() public params: ICellRendererParams;

  public get rowData(): PlanningTimeFundRowData {
    return this.params.data;
  }
}
