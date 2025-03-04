import { TaskModel, UserShortModel } from '@app/declarations';

/** @deprecated remove with old project pages */
export interface RichTaskModel extends TaskModel {
  displayUsers: string;
  users: UserShortModel[];
}
