import { MarkParameterType } from '../enums';
import { MarkParameterKeyValuePair } from './mark-parameter-key-value-pair.model';

export interface MarkParameterModel {
  id: string;
  name: string;
  description: string;
  unit: string;
  type: MarkParameterType;
  variableName: string;
  availableValues: MarkParameterKeyValuePair[];
  markId: string;
  isEnabled: boolean;
}
