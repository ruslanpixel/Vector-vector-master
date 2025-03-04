import { AcceptStatus } from '..';
import { ActualTimeStatus } from '../enums/actual-time-status.enum';

export interface TaskDetailDatesFilterData {
  status: AcceptStatus;
  actualTime: ActualTimeStatus;
}
