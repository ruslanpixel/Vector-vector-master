import { ChangeDetectionStrategy, Component, ViewEncapsulation } from '@angular/core';
import { PlanningLegendStageMarkModel } from '@app/declarations';
import { PlanningCalendarCellBase } from '@app/declarations/classes/abstract';

@Component({
  selector: 'app-stage-mark-calendar-cell',
  templateUrl: './stage-mark-calendar-cell.component.html',
  styleUrls: ['./stage-mark-calendar-cell.component.scss'],
  encapsulation: ViewEncapsulation.Emulated,
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class StageMarkCalendarCellComponent extends PlanningCalendarCellBase<PlanningLegendStageMarkModel> {
  protected select(): void {
    // not implemented
  }
  protected selectionCompleteHandler(): void {
    // not implemented
  }
}
