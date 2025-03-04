import { Injectable } from '@angular/core';
import { UpdateMarkTeamsAndDate, UpdateStageMarkStatus, UpdateTaskStatus } from '@app/declarations';
import { Subject } from 'rxjs';

/** @deprecated */
@Injectable({ providedIn: 'root' })
export class WorkingGroupUpdateDataService {
  public readonly updateMarkTeamsAndDate$: Subject<UpdateMarkTeamsAndDate> = new Subject();
  public readonly updateTaskStatus$: Subject<UpdateTaskStatus> = new Subject();
  public readonly updateStageMarkStatus$: Subject<UpdateStageMarkStatus> = new Subject();
}
