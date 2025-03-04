import { Duration } from '@app/declarations/interfaces/duration.interface';

export interface TaskDetailPeriodChangedModel {
  oldPeriod: Duration;
  newPeriod: Duration;
}
