import { TaskStatus } from '../enums';
import { TaskCardModel, TimesheetValidFilterValuesModel } from '../models';

export interface TaskCardsWithFilters {
  tasks: Map<TaskStatus, TaskCardModel[]>;
  availableFilterValues: TimesheetValidFilterValuesModel;
}
