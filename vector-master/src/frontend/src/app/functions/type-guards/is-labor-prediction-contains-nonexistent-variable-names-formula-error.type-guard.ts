import { LaborPredictionWrongFormulaErrorType } from '@app/declarations/enums';
import {
  LaborPredictionContainsNonexistentVariableNamesFormulaErrorContentModel,
  LaborPredictionWrongFormulaErrorModel
} from '@app/declarations/models';

export function isLaborPredictionContainsNonexistentVariableNamesFormulaError(
  wrongFormulaError: LaborPredictionWrongFormulaErrorModel
): wrongFormulaError is LaborPredictionWrongFormulaErrorModel<
  LaborPredictionContainsNonexistentVariableNamesFormulaErrorContentModel
> {
  return wrongFormulaError.type === LaborPredictionWrongFormulaErrorType.ContainsNonexistentVariableNames;
}
