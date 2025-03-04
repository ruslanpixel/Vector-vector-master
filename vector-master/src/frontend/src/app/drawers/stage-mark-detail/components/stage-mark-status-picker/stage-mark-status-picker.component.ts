import { ChangeDetectionStrategy, Component, Input } from '@angular/core';
import { StageMarkDetailModel, StageMarkStatus } from '@app/declarations';
import { StageMarkDetailActions } from '@app/stores';
import { Store } from '@ngxs/store';
import { isNullOrUndefined } from 'util';

@Component({
  selector: 'app-stage-mark-status-picker',
  templateUrl: './stage-mark-status-picker.component.html',
  styleUrls: ['./stage-mark-status-picker.component.scss'],
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class StageMarkStatusPickerComponent {
  @Input() public stageMark: StageMarkDetailModel;

  public readonly statuses: StageMarkStatus[] = [StageMarkStatus.New, StageMarkStatus.InProgress, StageMarkStatus.Done];

  constructor(private readonly store: Store) {}
  public get availableStatuses(): StageMarkStatus[] {
    if (isNullOrUndefined(this.stageMark)) {
      return undefined;
    }
    return this.stageMark.status === StageMarkStatus.New
      ? this.statuses.filter(
          (status: StageMarkStatus) => status !== this.stageMark.status && status !== StageMarkStatus.Done
        )
      : this.statuses.filter((status: StageMarkStatus) => status !== this.stageMark.status);
  }

  public changeStatus(status: StageMarkStatus): void {
    this.store.dispatch(new StageMarkDetailActions.UpdateStatus(status));
  }
}
