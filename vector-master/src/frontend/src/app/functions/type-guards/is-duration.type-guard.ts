import { Duration } from '@app/declarations/interfaces';

export function isDuration(value: unknown): value is Duration {
  return value.hasOwnProperty('start') && value.hasOwnProperty('end');
}
