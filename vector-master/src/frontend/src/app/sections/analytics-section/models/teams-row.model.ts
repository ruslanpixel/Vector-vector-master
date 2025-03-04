import { BaseRowModel } from './base-row.model';

export interface TeamsRowModel extends BaseRowModel {
  teamId: string;
  teamName: string;
}
