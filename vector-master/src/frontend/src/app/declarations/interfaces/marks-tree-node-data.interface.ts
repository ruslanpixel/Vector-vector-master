import { FolderTreeModel, MarkTreeModel, PartMarkNodeModel } from '../models';

export interface MarksTreeNodeData {
  type: 'folder' | 'mark' | 'part-mark';
  data: FolderTreeModel | MarkTreeModel | PartMarkNodeModel;
}
