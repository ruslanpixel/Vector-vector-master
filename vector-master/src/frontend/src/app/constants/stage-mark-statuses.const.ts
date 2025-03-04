import { StageMarkStatus } from '@app/declarations/enums/stage-mark-status.enum';
import { StageMarkStatusInfo } from '@app/declarations/interfaces/stage-mark-status-info.interface';

export const STAGE_MARK_STATUSES: Map<StageMarkStatus, StageMarkStatusInfo> = new Map([
  [
    StageMarkStatus.New,
    {
      status: StageMarkStatus.New,
      label: 'Новая задача',
      iconName: 'paper-plane'
    }
  ],
  [
    StageMarkStatus.InProgress,
    {
      status: StageMarkStatus.InProgress,
      label: 'В работе',
      iconName: 'hourglass'
    }
  ],
  [
    StageMarkStatus.Done,
    {
      status: StageMarkStatus.Done,
      label: 'Завершена',
      iconName: 'checkmark-circle'
    }
  ]
]);
