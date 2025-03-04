import { StageExpandableTreeModel } from '../models/stage-expandable-tree.model';

/** @deprecated remove with old project pages */
export interface PlaneTreeNode {
  id: string;
  parentId: string;
  childId: number;
  name: string;
  description: string;
  pathLabel: string;
  cost: number;

  startDate: Date;
  endDate: Date;

  isSpecial: boolean;
  isExpanded: boolean;
  isVisible: boolean;
  isLoading: boolean;
  canDelete: boolean;
  tasksCount: number;
  incomesCount: number;
  expensesCount: number;
  documentsCount: number;
  stageMarksCount: number;

  hasChildren: boolean;
  associatedHierarchicalModel: StageExpandableTreeModel;
}
