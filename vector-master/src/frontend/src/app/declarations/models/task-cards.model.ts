import { TaskCardModel } from '.';
import { TaskStatus } from '../enums';

export type TaskCardsModel = {
  [key in TaskStatus]: TaskCardModel[];
};
