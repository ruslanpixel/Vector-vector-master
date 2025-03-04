import {
  LaborPredictionContainsNonexistentVariableNamesFormulaErrorContentModel,
  LaborPredictionContainsNotAllEnabledVariableNamesFormulaErrorContentModel,
  LaborPredictionInvalidCharactersFormulaErrorContentModel,
  LaborPredictionParseFormulaErrorContentModel
} from '../models';

export type LaborPredictionWrongFormulaErrorContent =
  | LaborPredictionContainsNonexistentVariableNamesFormulaErrorContentModel
  | LaborPredictionContainsNotAllEnabledVariableNamesFormulaErrorContentModel
  | LaborPredictionInvalidCharactersFormulaErrorContentModel
  | LaborPredictionParseFormulaErrorContentModel
  | {};
