import { ChangeDetectionStrategy, Component, Inject, ViewEncapsulation } from '@angular/core';
import { MODAL_DATA_TOKEN } from '@app/constants';
import { ConfirmModalData } from '@app/declarations';
import { ModalRef } from '@app/declarations/classes/common';

@Component({
  selector: 'app-confirm-modal',
  templateUrl: './confirm-modal.component.html',
  styleUrls: ['./confirm-modal.component.scss'],
  encapsulation: ViewEncapsulation.Emulated,
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class ConfirmModalComponent {
  constructor(
    @Inject(MODAL_DATA_TOKEN) public readonly data: ConfirmModalData,
    private readonly modalRef: ModalRef<boolean>
  ) {}

  public close(): void {
    this.modalRef.close();
  }

  public cancel(): void {
    this.modalRef.close(false);
  }

  public confirm(): void {
    this.modalRef.close(true);
  }
}
