import { Duration } from '@app/declarations/interfaces/duration.interface';

import { dateClearTime } from './date-clear-time.function';

export function clearDuration(duration: Duration): Duration {
  return {
    start: dateClearTime(duration.start),
    end: dateClearTime(duration.end)
  };
}
