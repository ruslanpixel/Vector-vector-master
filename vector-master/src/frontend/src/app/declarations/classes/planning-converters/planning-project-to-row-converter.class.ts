import { PlanningLegendProjectModel } from '@app/declarations';
import { PlanningRowType } from '@app/declarations/enums';

import { PlanningRowData } from '../../interfaces';
import { PlanningEntityToRowConverter } from '../abstract/planning-entity-to-row-converter.abstract';
import { PlanningStageToRowConverter } from './planning-stage-to-row-converter.class';

export class PlanningProjectToRowConverter extends PlanningEntityToRowConverter<PlanningLegendProjectModel> {
  protected convertEntityToRow(project: PlanningLegendProjectModel): PlanningRowData {
    const projectRow: PlanningRowData<PlanningLegendProjectModel> = {
      id: project.projectId,
      type: PlanningRowType.Project,
      data: project,
      expanded: this.needToExpand || this.expandedRowIds.has(project.projectId),
      show: true,
      children: [],
      parent: null
    };

    const children: PlanningRowData[] = new PlanningStageToRowConverter(
      projectRow,
      this.expandedRowIds,
      this.needToExpand
    ).convertEntitiesToRows(project.stages);

    return {
      ...projectRow,
      children
    };
  }
}
