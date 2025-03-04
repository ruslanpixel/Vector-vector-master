import { PlanningLegendUserTaskModel } from '@app/declarations';

import { PlanningRowType } from '../../enums';
import { PlanningRowData } from '../../interfaces';
import { PlanningEntityToRowConverter } from '../abstract/planning-entity-to-row-converter.abstract';

export class PlanningUserTaskToRowConverter extends PlanningEntityToRowConverter<PlanningLegendUserTaskModel> {
  protected convertEntityToRow(userTask: PlanningLegendUserTaskModel): PlanningRowData {
    const taskStatusRow: PlanningRowData<PlanningLegendUserTaskModel> = {
      id: userTask.taskId,
      type: PlanningRowType.UserTask,
      data: userTask,
      expanded: true,
      show: this.parentRow.expanded && this.parentRow.show,
      children: [],
      parent: this.parentRow
    };

    return taskStatusRow;
  }
}
