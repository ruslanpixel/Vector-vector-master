import { MinutesToHoursFormat } from '@app/declarations';

import { getHoursAndMinutesFromMinutes } from './get-hours-ang-minutes-from-minutes.function';

export function minutesToHoursAndMinutes(minutes: number, format: MinutesToHoursFormat = 'delimiter'): string {
  const isNegative: boolean = minutes < 0;

  const [roundedHours, roundedMinutes]: [number, number] = getHoursAndMinutesFromMinutes(minutes);

  if (Object.is(roundedMinutes, 0)) {
    switch (format) {
      case 'units':
        return `${isNegative ? '-' : ''}${roundedHours} ч`;
      case 'delimiter':
      default:
        return `${isNegative ? '-' : ''}${roundedHours}`;
    }
  }

  const displayMinutes: string = roundedMinutes < 10 ? `0${roundedMinutes}` : roundedMinutes.toString();

  switch (format) {
    case 'units':
      return `${isNegative ? '-' : ''}${roundedHours} ч ${displayMinutes} м`;
    case 'delimiter':
    default:
      return `${isNegative ? '-' : ''}${roundedHours}:${displayMinutes}`;
  }
}
