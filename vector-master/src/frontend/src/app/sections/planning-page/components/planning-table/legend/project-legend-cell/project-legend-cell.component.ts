import { ChangeDetectionStrategy, Component, ViewEncapsulation } from '@angular/core';
import { PlanningLegendProjectModel } from '@app/declarations';
import { PlanningLegendCellBase } from '@app/declarations/classes/abstract';
import { PlanningRowsService } from '@app/sections/planning-page/services/planning-rows.service';
import { PlanningTimeService } from '@app/sections/planning-page/services/planning-time.service';

@Component({
  selector: 'app-project-legend-cell',
  templateUrl: './project-legend-cell.component.html',
  styleUrls: ['./project-legend-cell.component.scss'],
  encapsulation: ViewEncapsulation.Emulated,
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class ProjectLegendCellComponent extends PlanningLegendCellBase<PlanningLegendProjectModel> {
  constructor(planningRowsService: PlanningRowsService, planningTimeService: PlanningTimeService) {
    super(planningRowsService, planningTimeService);
  }
  public expansionToggle(): void {
    this.planningRowsService.toggleRowExpansion(this.rowId);
  }
}
