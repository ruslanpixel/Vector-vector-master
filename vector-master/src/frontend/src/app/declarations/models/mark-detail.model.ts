import { TemplateTask } from '.';
import { CheckListModel } from './check-list.model';
import { MarkModel } from './mark.model';

export interface MarkDetailModel extends MarkModel {
  checkList: CheckListModel;
  templateTasks: TemplateTask[];
  templateTasksOrder: string[];
  isPartMark: boolean;
}
