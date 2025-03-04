import { PlanningLegendStageMarkModel } from '@app/declarations';

import { PlanningRowType } from '../../enums';
import { PlanningRowData } from '../../interfaces';
import { PlanningEntityToRowConverter } from '../abstract/planning-entity-to-row-converter.abstract';
import { PlanningUserTaskToRowConverter } from './planning-user-task-to-row-converter.class';

export class PlanningStageMarkToRowConverter extends PlanningEntityToRowConverter<PlanningLegendStageMarkModel> {
  protected convertEntityToRow(stageMark: PlanningLegendStageMarkModel): PlanningRowData {
    const stageMarkRow: PlanningRowData<PlanningLegendStageMarkModel> = {
      id: stageMark.stageMarkId,
      type: PlanningRowType.StageMark,
      data: stageMark,
      expanded: this.needToExpand || this.expandedRowIds.has(stageMark.stageMarkId),
      show: this.parentRow.expanded && this.parentRow.show,
      children: [],
      parent: this.parentRow
    };

    const children: PlanningRowData[] = new PlanningUserTaskToRowConverter(
      stageMarkRow,
      this.expandedRowIds,
      this.needToExpand
    ).convertEntitiesToRows(stageMark.userTasks);

    return {
      ...stageMarkRow,
      children
    };
  }
}
