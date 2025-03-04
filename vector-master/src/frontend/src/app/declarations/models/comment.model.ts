import { AuthUserModel } from '@app/declarations';

export interface CommentModel {
  id: string;
  createdBy: AuthUserModel;
  createdDate: Date;
  date: Date;
  createdForId: string;
  text: string;
}
