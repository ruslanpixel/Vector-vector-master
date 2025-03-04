import { LaborPredictionErrorType } from '../enums';
import { LaborPredictionCheckErrorContent } from '../types';

export interface LaborPredictionCheckErrorModel<ContentT = LaborPredictionCheckErrorContent> {
  type: LaborPredictionErrorType;
  content: ContentT;
}
