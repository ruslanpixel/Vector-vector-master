import { PlannedServiceTask } from '.';
import { PlanningTimeFundDateModel } from '../models';

export interface PlanningTimeFundDateWithServiceTasks extends PlanningTimeFundDateModel {
  plannedServiceTasks: PlannedServiceTask[];
}
