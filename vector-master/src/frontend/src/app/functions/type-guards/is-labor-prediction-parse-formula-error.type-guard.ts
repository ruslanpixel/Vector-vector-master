import { LaborPredictionWrongFormulaErrorType } from '@app/declarations/enums';
import {
  LaborPredictionParseFormulaErrorContentModel,
  LaborPredictionWrongFormulaErrorModel
} from '@app/declarations/models';

export function isLaborPredictionParseFormulaError(
  wrongFormulaError: LaborPredictionWrongFormulaErrorModel
): wrongFormulaError is LaborPredictionWrongFormulaErrorModel<LaborPredictionParseFormulaErrorContentModel> {
  return wrongFormulaError.type === LaborPredictionWrongFormulaErrorType.Parse;
}
