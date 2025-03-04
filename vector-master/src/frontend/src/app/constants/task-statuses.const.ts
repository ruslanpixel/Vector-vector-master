import { TaskStatus } from '@app/declarations/enums';
import { TaskStatusInfo } from '@app/declarations/interfaces';

export const TASK_STATUSES: Map<TaskStatus, TaskStatusInfo> = new Map([
  [
    TaskStatus.New,
    {
      status: TaskStatus.New,
      label: 'Новая задача',
      iconName: 'paper-plane'
    }
  ],
  [
    TaskStatus.InProgress,
    {
      status: TaskStatus.InProgress,
      label: 'В работе',
      iconName: 'hourglass'
    }
  ],
  [
    TaskStatus.Paused,
    {
      status: TaskStatus.Paused,
      label: 'Пауза',
      iconName: 'pause'
    }
  ],
  [
    TaskStatus.Decline,
    {
      status: TaskStatus.Decline,
      label: 'На доработке',
      iconName: 'arrow-undo-circle'
    }
  ],
  [
    TaskStatus.InReview,
    {
      status: TaskStatus.InReview,
      label: 'На проверке',
      iconName: 'people'
    }
  ],
  [
    TaskStatus.Done,
    {
      status: TaskStatus.Done,
      label: 'Завершена',
      iconName: 'checkmark-circle'
    }
  ]
]);
