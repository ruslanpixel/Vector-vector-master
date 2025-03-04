import { BaseRowModel } from './base-row.model';

export interface ProjectsRowModel extends BaseRowModel {
  projectId: string;
  projectName: string;
}
