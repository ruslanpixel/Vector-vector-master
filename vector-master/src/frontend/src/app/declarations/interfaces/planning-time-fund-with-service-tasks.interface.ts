import { PlanningTimeFundTeamWithServiceTasks } from '.';
import { PlanningTimeFundModel } from '../models';

export interface PlanningTimeFundWithServiceTasks extends PlanningTimeFundModel {
  teams: PlanningTimeFundTeamWithServiceTasks[];
}
