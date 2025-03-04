import { StageMarkParameterValue } from '../interfaces';
import { Duration } from '../interfaces/duration.interface';
import { DocumentInfoModel } from './document-info.model';
import { MarkParameterModel } from './mark-parameter.model';

export interface MasterStageMarkCurrentMarkModel {
  markName: string;
  markId: string;
  description: string;
  dateRange: Duration;
  documents: DocumentInfoModel[];
  labor: number;
  parameters: MarkParameterModel[];
  parameterValues: StageMarkParameterValue[];
}
