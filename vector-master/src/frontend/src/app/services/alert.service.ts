import { Injectable } from '@angular/core';
import { AlertToastData, AlertType } from '@app/declarations';
import { ToastsService } from '@app/features/toast/services/toasts.service';
import { AlertToastComponent } from '@app/toasts';

@Injectable({
  providedIn: 'root'
})
export class AlertService {
  constructor(private readonly toastsService: ToastsService) {}

  public error(message: string, errorCode?: string | number, timeToDismiss: number = null): void {
    this.toastsService.open<AlertToastComponent, AlertToastData>(AlertToastComponent, {
      data: {
        type: AlertType.error,
        iconName: 'alert-circle-outline',
        message,
        errorCode
      },
      timeToDismiss
    });
  }

  public warning(message: string, timeToDismiss: number = null): void {
    this.toastsService.open<AlertToastComponent, AlertToastData>(AlertToastComponent, {
      data: {
        type: AlertType.warning,
        iconName: 'warning-outline',
        message
      },
      timeToDismiss
    });
  }

  public info(message: string, timeToDismiss: number = null): void {
    this.toastsService.open<AlertToastComponent, AlertToastData>(AlertToastComponent, {
      data: {
        type: AlertType.info,
        iconName: 'alert-circle-outline',
        message
      },
      timeToDismiss
    });
  }

  public success(message: string, timeToDismiss: number = null): void {
    this.toastsService.open<AlertToastComponent, AlertToastData>(AlertToastComponent, {
      data: {
        type: AlertType.success,
        iconName: 'checkmark-circle-outline',
        message
      },
      timeToDismiss
    });
  }
}
