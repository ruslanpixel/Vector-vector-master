import { ChangeDetectionStrategy, Component, Inject, ViewEncapsulation } from '@angular/core';
import { TOAST_DATA_TOKEN } from '@app/constants';
import { AlertToastData } from '@app/declarations';
import { ToastRef } from '@app/declarations/classes/common';

@Component({
  selector: 'app-alert-toast',
  templateUrl: './alert-toast.component.html',
  styleUrls: ['./alert-toast.component.scss'],
  encapsulation: ViewEncapsulation.Emulated,
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class AlertToastComponent {
  constructor(@Inject(TOAST_DATA_TOKEN) public readonly data: AlertToastData, private readonly toastRef: ToastRef) {}

  public close(): void {
    this.toastRef.close();
  }
}
