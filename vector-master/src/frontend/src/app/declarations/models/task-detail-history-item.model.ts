import { TaskHistoryItemType } from '../enums/task-history-item-type.enum';

export interface TaskDetailHistoryItemModel {
  createdById: string;
  date: Date;
  type: TaskHistoryItemType;
  data: {};
}
