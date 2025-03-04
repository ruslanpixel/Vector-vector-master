import { Duration } from '.';

export interface TaskDetailNewStateAction {
  projectId: string;
  projectName: string;
  stageId: string;
  stageName: string;
  stageMarkId: string;
  stageMarkName: string;
  stageMarkFullName: string;
  stageMarkDuration: Duration;
}
