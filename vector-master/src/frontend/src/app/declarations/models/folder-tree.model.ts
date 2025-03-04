import { PartMarkNodeModel } from '@app/declarations/models/part-mark-node.model';

import { MarkModel } from './mark.model';

export interface MarkTreeModel extends MarkModel {
  parts: PartMarkNodeModel[];
  tasksCount: number;
  templateTasksCount: number;
  stageMarksCount: number;
}

export interface FolderTreeModel {
  id: string;
  name: string;
  children: FolderTreeModel[];
  marks: MarkTreeModel[];
}
