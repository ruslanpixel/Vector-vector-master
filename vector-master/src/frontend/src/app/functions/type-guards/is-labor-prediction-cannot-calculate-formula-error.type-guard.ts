import { LaborPredictionWrongFormulaErrorType } from '@app/declarations/enums';
import {
  LaborPredictionCannotCalculateFormulaErrorContentModel,
  LaborPredictionWrongFormulaErrorModel
} from '@app/declarations/models';

export function isLaborPredictionCannotCalculateFormulaError(
  wrongFormulaError: LaborPredictionWrongFormulaErrorModel
): wrongFormulaError is LaborPredictionWrongFormulaErrorModel<LaborPredictionCannotCalculateFormulaErrorContentModel> {
  return wrongFormulaError.type === LaborPredictionWrongFormulaErrorType.CannotCalculate;
}
