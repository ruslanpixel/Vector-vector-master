import { AuthUserModel } from '@app/declarations';

export interface TotalEmployeeHoursModel {
  employee: AuthUserModel;
  totalPlannedMinutes: number;
  totalActualMinutes: number;
}
