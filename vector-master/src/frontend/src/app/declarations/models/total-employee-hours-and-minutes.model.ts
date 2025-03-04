import { AuthUserModel } from '@app/declarations';

export interface TotalEmployeeHoursAndMinutesModel {
  employee: AuthUserModel;
  totalPlannedMinutes: string;
  totalActualMinutes: string;
}
