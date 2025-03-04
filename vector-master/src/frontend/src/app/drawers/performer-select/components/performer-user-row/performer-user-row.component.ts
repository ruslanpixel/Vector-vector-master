import { AsyncPipe } from '@angular/common';
import { ChangeDetectionStrategy, Component, EventEmitter, Input, Output } from '@angular/core';
import { PerformerUserModel } from '@app/declarations/models/performer-user.model';

@Component({
  selector: 'app-performer-user-row',
  templateUrl: './performer-user-row.component.html',
  styleUrls: ['./performer-user-row.component.scss'],
  changeDetection: ChangeDetectionStrategy.OnPush,
  providers: [AsyncPipe]
})
export class PerformerUserRowComponent {
  @Input()
  public performer: PerformerUserModel;

  @Input()
  public canSelect: boolean;

  @Output()
  public selectPerformer: EventEmitter<void> = new EventEmitter<void>();

  public select(): void {
    this.selectPerformer.emit();
  }
}
