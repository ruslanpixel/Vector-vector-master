import { CalendarDayModel } from '@app/declarations';

export interface ExCalendarDayModel extends CalendarDayModel {
  isWeekend: boolean;
  shortDayHours: number;
}
