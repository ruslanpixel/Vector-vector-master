import { ChangeDetectionStrategy, Component, EventEmitter, Input, Output, ViewEncapsulation } from '@angular/core';

@Component({
  selector: 'app-modal-layout',
  templateUrl: './modal-layout.component.html',
  styleUrls: ['./modal-layout.component.scss'],
  encapsulation: ViewEncapsulation.Emulated,
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class ModalLayoutComponent {
  @Output() public closeClick: EventEmitter<void> = new EventEmitter();
  @Input() public modalTitle: string = '';
  @Input() public contentPaddingPx: number = 16;

  public close(): void {
    this.closeClick.emit();
  }
}
