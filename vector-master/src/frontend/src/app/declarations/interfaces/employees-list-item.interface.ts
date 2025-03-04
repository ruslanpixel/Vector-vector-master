import { AuthUserModel } from '@app/declarations';

export interface EmployeesListItemInterface {
  selected: boolean;
  employee: Partial<AuthUserModel>;
}
