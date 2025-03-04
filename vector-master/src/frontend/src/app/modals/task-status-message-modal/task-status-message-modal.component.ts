import { ChangeDetectionStrategy, Component, ViewEncapsulation } from '@angular/core';
import { FormControl, Validators } from '@angular/forms';
import { ModalRef } from '@app/declarations/classes/common';

@Component({
  selector: 'app-task-status-message-modal',
  templateUrl: './task-status-message-modal.component.html',
  styleUrls: ['./task-status-message-modal.component.scss'],
  encapsulation: ViewEncapsulation.Emulated,
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class TaskStatusMessageModalComponent {
  public readonly formControl: FormControl = new FormControl('', Validators.required);

  constructor(private readonly modalRef: ModalRef<string>) {}

  public cancel(): void {
    this.modalRef.close(null);
  }

  public confirm(): void {
    if (this.formControl.invalid) {
      return;
    }
    this.modalRef.close(this.formControl.value);
  }
}
