import { MarkWithTasksModel } from '@app/declarations/models/mark-with-tasks.model';

import { RichTaskModel } from './rich-task.model';

/** @deprecated remove with old project pages */
export interface RichMarkWithTasksModel extends MarkWithTasksModel {
  isExpanded: boolean;
  displayTeams: string;
  richTasks: RichTaskModel[];
}
