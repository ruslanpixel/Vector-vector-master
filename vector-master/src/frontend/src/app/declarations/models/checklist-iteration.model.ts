import { ChecklistIterationCheckStatus } from '../enums/checklist-iteration-check-status.enum';
import { ChecklistIterationStatus } from '../enums/checklist-iteration-status.enum';
import { ChecklistRole } from '../enums/checklist-role.enum';
import { Duration } from '../interfaces/duration.interface';
import { CheckListModel } from './check-list.model';
import { ChecklistComment } from './checklist-comment.model';

export interface ChecklistIterationCheck {
  status: ChecklistIterationCheckStatus;
  items: boolean[];
}

export interface ChecklistIterationShortModel {
  id: string;
  activeStatus: ChecklistIterationStatus;
  commentsCount: number;
  dateRange: Duration;
}

export interface ChecklistIterationModel extends ChecklistIterationShortModel {
  checkList: CheckListModel;
  currentInspectorRole: ChecklistRole;
  checks: ChecklistIterationCheck[];
  comments: ChecklistComment[];
}
