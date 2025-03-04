import { PlanningLegendUserTaskModel, PlanningRowData, PlanningRowType } from '@app/declarations';

export function isPlanningUserTaskRow(
  rowData: PlanningRowData
): rowData is PlanningRowData<PlanningLegendUserTaskModel> {
  return rowData.type === PlanningRowType.UserTask;
}
