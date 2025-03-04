import { LaborPredictionWrongFormulaErrorType } from '@app/declarations/enums';
import { LaborPredictionWrongFormulaErrorModel } from '@app/declarations/models';

export function isLaborPredictionNotSetFormulaError(
  wrongFormulaError: LaborPredictionWrongFormulaErrorModel
): wrongFormulaError is LaborPredictionWrongFormulaErrorModel<{}> {
  return wrongFormulaError.type === LaborPredictionWrongFormulaErrorType.NotSet;
}
