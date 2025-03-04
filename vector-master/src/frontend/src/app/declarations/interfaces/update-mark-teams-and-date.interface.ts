import { RichMarkWithTasksModel } from '../models';

export interface UpdateMarkTeamsAndDate {
  id: string;
  teamIds: string[];
  markDateRange: Partial<RichMarkWithTasksModel>;
}
