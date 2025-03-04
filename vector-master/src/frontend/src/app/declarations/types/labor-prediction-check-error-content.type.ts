import {
  LaborPredictionSamplesWithEmptyParametersErrorContentModel,
  LaborPredictionTooFewSamplesErrorContentModel,
  LaborPredictionWrongFormulaErrorContentModel
} from '../models';

export type LaborPredictionCheckErrorContent =
  | LaborPredictionTooFewSamplesErrorContentModel
  | LaborPredictionSamplesWithEmptyParametersErrorContentModel
  | LaborPredictionWrongFormulaErrorContentModel;
