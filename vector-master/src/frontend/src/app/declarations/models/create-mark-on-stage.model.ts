import { StringDuration } from '../interfaces/duration.interface';
import { StageMarkParameterValue } from '../interfaces/stage-mark-parameter-value.interface';

export interface CreateMarkOnStageModel {
  markId: string;
  description: string;
  dateRange: StringDuration;
  documentIds: string[];
  labor: number;
  values: StageMarkParameterValue[];
}
