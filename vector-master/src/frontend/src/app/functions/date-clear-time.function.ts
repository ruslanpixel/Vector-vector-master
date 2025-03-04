import { parse } from 'date-fns';

export function dateClearTime(date: Date | string): Date {
  const parsedDate: Date = parse(date);
  return new Date(parsedDate.setHours(0, 0, 0, 0));
}
