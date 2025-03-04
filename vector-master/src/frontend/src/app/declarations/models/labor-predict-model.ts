import { LaborPredictionErrorType } from '../enums';

export interface LaborPredictModel {
  predictedLabor: number;
  errorTypes: LaborPredictionErrorType[];
}
