import { LaborPredictionErrorType } from '@app/declarations/enums';
import { LaborPredictionCheckErrorModel, LaborPredictionWrongFormulaErrorContentModel } from '@app/declarations/models';

export function isLaborPredictionWrongFormulaError(
  checkError: LaborPredictionCheckErrorModel
): checkError is LaborPredictionCheckErrorModel<LaborPredictionWrongFormulaErrorContentModel> {
  return checkError.type === LaborPredictionErrorType.WrongFormula;
}
