import { Duration } from '../interfaces/duration.interface';

export interface StageModel {
  id: string;
  parentId: string;
  projectId: string;
  name: string;
  description: string;
  startDate: Date;
  endDate: Date;
  isSpecial: boolean;
  availableDateRange?: Duration;
  workingGroupCosts?: number;
  travelExpenses?: number;
  cost?: number;
}
