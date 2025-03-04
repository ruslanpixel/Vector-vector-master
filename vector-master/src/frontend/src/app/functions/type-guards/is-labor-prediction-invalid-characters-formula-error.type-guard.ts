import { LaborPredictionWrongFormulaErrorType } from '@app/declarations/enums';
import {
  LaborPredictionInvalidCharactersFormulaErrorContentModel,
  LaborPredictionWrongFormulaErrorModel
} from '@app/declarations/models';

export function isLaborPredictionInvalidCharactersFormulaError(
  wrongFormulaError: LaborPredictionWrongFormulaErrorModel
): wrongFormulaError is LaborPredictionWrongFormulaErrorModel<
  LaborPredictionInvalidCharactersFormulaErrorContentModel
> {
  return wrongFormulaError.type === LaborPredictionWrongFormulaErrorType.InvalidCharacters;
}
