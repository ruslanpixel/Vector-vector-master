import { PlanningTimeFundUserWithServiceTasks } from '.';
import { PlanningTimeFundTeamModel } from '../models';

export interface PlanningTimeFundTeamWithServiceTasks extends PlanningTimeFundTeamModel {
  users: PlanningTimeFundUserWithServiceTasks[];
}
