import { LaborPredictionCheckErrorModel } from '.';

export interface LaborPredictionCheckModel {
  success: boolean;
  errors: LaborPredictionCheckErrorModel[];
}
