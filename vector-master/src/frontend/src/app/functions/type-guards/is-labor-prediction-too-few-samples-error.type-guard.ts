import { LaborPredictionErrorType } from '@app/declarations/enums';
import {
  LaborPredictionCheckErrorModel,
  LaborPredictionTooFewSamplesErrorContentModel
} from '@app/declarations/models';

export function isLaborPredictionTooFewSamplesError(
  checkError: LaborPredictionCheckErrorModel
): checkError is LaborPredictionCheckErrorModel<LaborPredictionTooFewSamplesErrorContentModel> {
  return checkError.type === LaborPredictionErrorType.TooFewSamples;
}
