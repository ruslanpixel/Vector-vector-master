import { Injectable } from '@angular/core';
import { Column } from '@app/declarations';

@Injectable()
/** @deprecated remove with old work plan */
export class WorkPlanColumnsService {
  public columns: Column[];

  public projectNameColumn: Column;
  public projectColumn: Column;
  public stageColumn: Column;
  public markColumn: Column;
  public taskColumn: Column;
  public userTaskStatusColumn: Column;
  public employeeColumn: Column;
  public teamsColumn: Column;
}
