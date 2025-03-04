import { ChangeDetectionStrategy, Component, Input, ViewEncapsulation } from '@angular/core';
import { STAGE_MARK_STATUSES } from '@app/constants/stage-mark-statuses.const';
import { StageMarkStatus } from '@app/declarations/enums/stage-mark-status.enum';
import { StageMarkStatusInfo } from '@app/declarations/interfaces/stage-mark-status-info.interface';

@Component({
  selector: 'app-stage-mark-status',
  templateUrl: './stage-mark-status.component.html',
  styleUrls: ['./stage-mark-status.component.scss'],
  encapsulation: ViewEncapsulation.Emulated,
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class StageMarkStatusComponent {
  @Input() public status: StageMarkStatus = StageMarkStatus.New;

  @Input() public isExpanded: boolean = false;

  private readonly stageMarkStatuses: Map<StageMarkStatus, StageMarkStatusInfo> = STAGE_MARK_STATUSES;

  public get stageMarkStatusInfo(): StageMarkStatusInfo {
    return this.stageMarkStatuses.get(this.status);
  }
}
