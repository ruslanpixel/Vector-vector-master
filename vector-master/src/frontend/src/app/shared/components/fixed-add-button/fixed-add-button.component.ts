import { Component, EventEmitter, Input, Output } from '@angular/core';

@Component({
  selector: 'app-fixed-add-button',
  templateUrl: './fixed-add-button.component.html',
  styleUrls: ['./fixed-add-button.component.scss']
})
export class FixedAddButtonComponent {
  @Input()
  public disabled: boolean;

  @Output()
  public click: EventEmitter<void> = new EventEmitter();
}
