import { TaskCardsModel, TimesheetValidFilterValuesModel } from '.';

export interface TaskCardsListModel {
  tasks: TaskCardsModel;
  validFilterValues: TimesheetValidFilterValuesModel;
}
