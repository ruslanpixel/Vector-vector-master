export function getHoursAndMinutesFromMinutes(minutes: number): [number, number] {
  const roundedHours: number = Math.abs(Math.trunc(minutes / 60));
  const roundedMinutes: number = Math.abs(Math.trunc(minutes % 60));

  return [roundedHours, roundedMinutes];
}
