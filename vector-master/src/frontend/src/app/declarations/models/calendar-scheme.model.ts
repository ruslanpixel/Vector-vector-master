import { CalendarSchemeDayModel } from '@app/declarations';

export interface CalendarSchemeModel {
  days: CalendarSchemeDayModel[];
  workingHours: number;
}
