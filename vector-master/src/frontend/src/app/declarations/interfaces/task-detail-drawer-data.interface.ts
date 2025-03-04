import { TaskDetailTab } from '../enums/task-detail-tab.enum';
import { TaskDetailDatesFilterData } from './task-detail-dates-filter-data.interface';

export interface TaskDetailDrawerData {
  taskId: string;
  canEdit: boolean;
  isDetached?: boolean;
  tab?: TaskDetailTab;
  filters?: TaskDetailDatesFilterData;
}
