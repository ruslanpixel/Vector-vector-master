import { PlanningTimeFundRowType } from '@app/declarations/enums';
import { PlanningTimeFundRowData, PlanningTimeFundUserWithServiceTasks } from '@app/declarations/interfaces';

export function isUserPlannningTimeFundRowData(
  planningTimeFundRowData: PlanningTimeFundRowData
): planningTimeFundRowData is PlanningTimeFundRowData<PlanningTimeFundUserWithServiceTasks> {
  return planningTimeFundRowData.type === PlanningTimeFundRowType.User;
}
