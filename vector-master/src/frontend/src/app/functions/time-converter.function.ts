import { Duration, StringDuration } from '@app/declarations';
import { addMinutes, parse } from 'date-fns';

// @todo needs refactoring

export function convertDateForBackend(date: Date): string {
  const dateToTransform: Date = parse(date);
  return addMinutes(dateToTransform, -dateToTransform.getTimezoneOffset()).toISOString();
}

export function parseDateFromBackend(stringDate: string | Date, addTimezoneOffset: boolean = true): Date {
  const originalDate: Date = parse(stringDate);
  if (addTimezoneOffset) {
    return addMinutes(originalDate, originalDate.getTimezoneOffset());
  }
  return originalDate;
}

export function parseDateFromBackendWithoutTimezoneOffset(stringDate: string | Date): Date {
  return parseDateFromBackend(stringDate, false);
}

export function parseDurationFromBackend(
  duration: StringDuration | Duration,
  addTimezoneOffset: boolean = true
): Duration {
  return {
    start: parseDateFromBackend(duration.start, addTimezoneOffset),
    end: parseDateFromBackend(duration.end, addTimezoneOffset)
  };
}

export function parseDurationFromBackendWithoutTimezoneOffset(duration: StringDuration | Duration): Duration {
  return {
    start: parseDateFromBackend(duration.start, false),
    end: parseDateFromBackend(duration.end, false)
  };
}
