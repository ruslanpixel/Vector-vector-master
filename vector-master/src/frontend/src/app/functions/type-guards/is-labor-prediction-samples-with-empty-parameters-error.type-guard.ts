import { LaborPredictionErrorType } from '@app/declarations/enums';
import {
  LaborPredictionCheckErrorModel,
  LaborPredictionSamplesWithEmptyParametersErrorContentModel
} from '@app/declarations/models';

export function isLaborPredictionSamplesWithEmptyParametersError(
  checkError: LaborPredictionCheckErrorModel
): checkError is LaborPredictionCheckErrorModel<LaborPredictionSamplesWithEmptyParametersErrorContentModel> {
  return checkError.type === LaborPredictionErrorType.SamplesWithEmptyParameters;
}
