import { ChangeDetectionStrategy, Component, Input, ViewEncapsulation } from '@angular/core';
import { PlanningRowData, PlanningRowType } from '@app/declarations';
import { ICellRendererParams } from 'ag-grid-community';

@Component({
  selector: 'app-legend-cell',
  templateUrl: './legend-cell.component.html',
  styleUrls: ['./legend-cell.component.scss'],
  encapsulation: ViewEncapsulation.Emulated,
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class LegendCellComponent {
  public readonly rowType: typeof PlanningRowType = PlanningRowType;

  @Input() public params: ICellRendererParams;

  public get rowData(): PlanningRowData {
    return this.params.data;
  }
}
