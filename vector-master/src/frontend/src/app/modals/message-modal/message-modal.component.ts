import { ChangeDetectionStrategy, Component, Inject, ViewEncapsulation } from '@angular/core';
import { MODAL_DATA_TOKEN } from '@app/constants';
import { ModalRef } from '@app/declarations/classes/common';

@Component({
  selector: 'app-message-modal',
  templateUrl: './message-modal.component.html',
  styleUrls: ['./message-modal.component.scss'],
  encapsulation: ViewEncapsulation.Emulated,
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class MessageModalComponent {
  constructor(
    @Inject(MODAL_DATA_TOKEN) public readonly message: string,
    private readonly modalRef: ModalRef<boolean>
  ) {}

  public cancel(): void {
    this.modalRef.close();
  }
}
