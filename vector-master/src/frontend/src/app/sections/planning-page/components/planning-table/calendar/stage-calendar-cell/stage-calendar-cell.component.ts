import { ChangeDetectionStrategy, Component, ViewEncapsulation } from '@angular/core';
import { PlanningLegendStageModel } from '@app/declarations';
import { PlanningCalendarCellBase } from '@app/declarations/classes/abstract';

@Component({
  selector: 'app-stage-calendar-cell',
  templateUrl: './stage-calendar-cell.component.html',
  styleUrls: ['./stage-calendar-cell.component.scss'],
  encapsulation: ViewEncapsulation.Emulated,
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class StageCalendarCellComponent extends PlanningCalendarCellBase<PlanningLegendStageModel> {
  protected select(): void {
    // not implemented
  }
  protected selectionCompleteHandler(): void {
    // not implemented
  }
}
