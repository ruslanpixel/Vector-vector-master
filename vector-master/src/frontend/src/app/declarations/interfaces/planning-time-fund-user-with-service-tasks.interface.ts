import { PlanningTimeFundDateWithServiceTasks } from '.';
import { PlanningServiceTaskModel, PlanningTimeFundUserModel } from '../models';

export interface PlanningTimeFundUserWithServiceTasks extends PlanningTimeFundUserModel {
  dates: PlanningTimeFundDateWithServiceTasks[];
  serviceTasks: PlanningServiceTaskModel[];
}
