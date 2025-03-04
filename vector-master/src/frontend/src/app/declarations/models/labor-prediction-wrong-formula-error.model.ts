import { LaborPredictionWrongFormulaErrorType } from '../enums';
import { LaborPredictionWrongFormulaErrorContent } from '../types';

export interface LaborPredictionWrongFormulaErrorModel<ContentT = LaborPredictionWrongFormulaErrorContent> {
  type: LaborPredictionWrongFormulaErrorType;
  content: ContentT;
}
