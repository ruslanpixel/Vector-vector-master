import { PlanningLegendTeamModel, PlanningLegendUserTaskModel } from '.';
import { StageMarkStatus } from '../enums';
import { Duration } from '../interfaces';

export interface PlanningLegendStageMarkModel {
  stageMarkId: string;
  stageMarkName: string;
  stageMarkFullName: string;
  stageMarkStatus: StageMarkStatus;
  markId: string;
  duration: Duration;
  teams: PlanningLegendTeamModel[];
  userTasks: PlanningLegendUserTaskModel[];
}
