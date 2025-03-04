import { Injectable } from '@angular/core';
import { PlanningTimeRow } from '@app/declarations';

@Injectable({
  providedIn: 'root'
})
export class PlanningModifiedTimeService {
  public modifiedTaskId: string = null;
  public lastTimeRowsState: Map<string, PlanningTimeRow> = null;
}
