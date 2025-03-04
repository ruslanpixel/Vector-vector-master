import { ChangeDetectionStrategy, Component, EventEmitter, Input, Output, ViewEncapsulation } from '@angular/core';

@Component({
  selector: 'app-drawer-layout',
  templateUrl: './drawer-layout.component.html',
  styleUrls: ['./drawer-layout.component.scss'],
  encapsulation: ViewEncapsulation.Emulated,
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class DrawerLayoutComponent {
  @Output() public closeClick: EventEmitter<void> = new EventEmitter();
  @Input() public drawerTitle: string = '';
  @Input() public contentPaddingPx: number = 16;

  public close(): void {
    this.closeClick.emit();
  }
}
