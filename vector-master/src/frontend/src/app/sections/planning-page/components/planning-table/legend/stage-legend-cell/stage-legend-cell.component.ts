import { ChangeDetectionStrategy, Component, ViewEncapsulation } from '@angular/core';
import { PlanningLegendStageModel } from '@app/declarations';
import { PlanningLegendCellBase } from '@app/declarations/classes/abstract';
import { PlanningRowsService } from '@app/sections/planning-page/services/planning-rows.service';
import { PlanningTimeService } from '@app/sections/planning-page/services/planning-time.service';

@Component({
  selector: 'app-stage-legend-cell',
  templateUrl: './stage-legend-cell.component.html',
  styleUrls: ['./stage-legend-cell.component.scss'],
  encapsulation: ViewEncapsulation.Emulated,
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class StageLegendCellComponent extends PlanningLegendCellBase<PlanningLegendStageModel> {
  constructor(planningRowsService: PlanningRowsService, planningTimeService: PlanningTimeService) {
    super(planningRowsService, planningTimeService);
  }

  public expansionToggle(): void {
    this.planningRowsService.toggleRowExpansion(this.rowId);
  }
}
