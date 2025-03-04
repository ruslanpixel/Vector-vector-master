export interface StageExpandableTreeModel {
  id: string;
  name: string;
  description: string;
  cost: number;
  startDate: Date;
  endDate: Date;

  isExpanded: boolean;
  isVisible: boolean;
  isLoading: boolean;
  tasksCount: number;
  incomesCount: number;
  expensesCount: number;
  documentsCount: number;
  stageMarksCount: number;

  parent: StageExpandableTreeModel | null;
  children: StageExpandableTreeModel[];
  isSpecial: boolean;
}
