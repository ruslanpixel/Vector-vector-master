import { PlanningDate } from '../interfaces';

export interface PlanningServiceTaskDateModel extends PlanningDate {
  date: Date;
  plannedMinutes: number;
}
