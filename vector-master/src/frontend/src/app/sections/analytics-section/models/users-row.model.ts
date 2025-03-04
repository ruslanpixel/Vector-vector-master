import { BaseRowModel } from './base-row.model';

export interface UsersRowModel extends BaseRowModel {
  userId: string;
  userName?: string;
}
