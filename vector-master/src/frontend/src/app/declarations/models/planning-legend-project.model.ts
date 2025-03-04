import { PlanningLegendStageModel } from '.';
import { Duration } from '../interfaces';

export interface PlanningLegendProjectModel {
  projectId: string;
  projectName: string;
  projectContractNumber: string;
  projectCode: string;
  duration: Duration;
  stages: PlanningLegendStageModel[];
}
