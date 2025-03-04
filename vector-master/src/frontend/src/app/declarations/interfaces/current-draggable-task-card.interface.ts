import { TaskCardModel } from '../models';

export interface CurrentDraggableTaskCard {
  element: HTMLElement;
  task: TaskCardModel;
}
