import { Duration } from '@app/declarations/interfaces/duration.interface';
import { MarkOldModel } from '@app/declarations/models/mark-old.model';

interface AbstractStagesTree {
  id: string;
  name: string;
  description: string;
  dateRange: Duration;
  tasksCount: number;
  incomesCount: number;
  expensesCount: number;
  documentsCount: number;
  stageMarksCount: number;
  isSpecial: boolean;
}

export interface ProjectStagesTree extends AbstractStagesTree {
  children: ProjectStagesTree[];
  cost: number;
  marks?: RichMarkModel[];
}

export interface RichMarkModel {
  id: string;
  mark: Partial<MarkOldModel>;
}

export interface PoorMarkModel {
  id: string;
  markId: string;
  tasksCount: number;
}

export interface PoorProjectStagesTree extends AbstractStagesTree {
  children: PoorProjectStagesTree[];
  cost: number;
  stageMarks?: PoorMarkModel[];
}
