import { MasterStageMarkCurrentMarkModel } from './master-stage-mark-current-mark.model';

export interface MasterStageMarkModel {
  projectId: string;
  stageId: string;
  marks: MasterStageMarkCurrentMarkModel[];
}
