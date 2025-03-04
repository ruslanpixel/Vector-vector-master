import { PlanningLegendStageModel } from '@app/declarations';

import { PlanningRowType } from '../../enums';
import { PlanningRowData } from '../../interfaces';
import { PlanningEntityToRowConverter } from '../abstract/planning-entity-to-row-converter.abstract';
import { PlanningStageMarkToRowConverter } from './planning-stage-mark-to-row-converter.class';

export class PlanningStageToRowConverter extends PlanningEntityToRowConverter<PlanningLegendStageModel> {
  protected convertEntityToRow(stage: PlanningLegendStageModel): PlanningRowData {
    const stageRow: PlanningRowData<PlanningLegendStageModel> = {
      id: stage.stageId,
      type: PlanningRowType.Stage,
      data: stage,
      expanded: this.needToExpand || this.expandedRowIds.has(stage.stageId),
      show: this.parentRow.expanded && this.parentRow.show,
      children: [],
      parent: this.parentRow
    };

    const children: PlanningRowData[] = new PlanningStageMarkToRowConverter(
      stageRow,
      this.expandedRowIds,
      this.needToExpand
    ).convertEntitiesToRows(stage.stageMarks);

    return {
      ...stageRow,
      children
    };
  }
}
