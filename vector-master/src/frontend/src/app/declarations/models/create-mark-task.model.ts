import { TaskPerformerModel } from './task-performer.model';

export interface CreateMarkTaskModel {
  name: string;
  description: string;
  startDate: string;
  endDate: string;
  performer: TaskPerformerModel;
}
