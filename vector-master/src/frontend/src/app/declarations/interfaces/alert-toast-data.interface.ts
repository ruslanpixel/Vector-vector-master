import { AlertType } from '../enums/alert-type.enum';

export interface AlertToastData {
  type: AlertType;
  iconName: string;
  message: string;
  errorCode?: string | number;
}
