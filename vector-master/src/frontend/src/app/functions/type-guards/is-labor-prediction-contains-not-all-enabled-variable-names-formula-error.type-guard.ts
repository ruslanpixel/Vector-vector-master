import { LaborPredictionWrongFormulaErrorType } from '@app/declarations/enums';
import {
  LaborPredictionContainsNotAllEnabledVariableNamesFormulaErrorContentModel,
  LaborPredictionWrongFormulaErrorModel
} from '@app/declarations/models';

export function isLaborPredictionContainsNotAllEnabledVariableNamesFormulaError(
  wrongFormulaError: LaborPredictionWrongFormulaErrorModel
): wrongFormulaError is LaborPredictionWrongFormulaErrorModel<
  LaborPredictionContainsNotAllEnabledVariableNamesFormulaErrorContentModel
> {
  return wrongFormulaError.type === LaborPredictionWrongFormulaErrorType.ContainsNotAllEnabledVariableNames;
}
