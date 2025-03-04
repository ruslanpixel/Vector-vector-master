import { Duration } from '@app/declarations';

export function isEntityDateRangeInSelectedDateRange(entityDuration: Duration, selectedDuration: Duration): boolean {
  return (
    (entityDuration.start <= selectedDuration.start && entityDuration.end >= selectedDuration.end) ||
    (entityDuration.start <= selectedDuration.start &&
      entityDuration.end >= selectedDuration.start &&
      entityDuration.end < selectedDuration.end) ||
    (entityDuration.start <= selectedDuration.end &&
      entityDuration.end >= selectedDuration.end &&
      entityDuration.start > selectedDuration.start) ||
    (entityDuration.start >= selectedDuration.start && entityDuration.end <= selectedDuration.end)
  );
}
