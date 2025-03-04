import { PlanningLegendStageMarkModel } from '.';
import { Duration } from '../interfaces';

export interface PlanningLegendStageModel {
  stageId: string;
  stageName: string;
  duration: Duration;
  stageMarks: PlanningLegendStageMarkModel[];
}
