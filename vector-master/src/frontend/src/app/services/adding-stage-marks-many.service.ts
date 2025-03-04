import { Injectable } from '@angular/core';
import { StagesTreeAddMarksAction } from '@app/declarations/interfaces/stages-tree-add-marks-action.interface';
import { BehaviorSubject } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
/** @deprecated remove with old project pages */
export class AddingStageMarksManyService {
  public selectedProjectId$: BehaviorSubject<string> = new BehaviorSubject<string>(null);
  public selectedStageId$: BehaviorSubject<string> = new BehaviorSubject<string>(null);
  public addedMarks$: BehaviorSubject<StagesTreeAddMarksAction> = new BehaviorSubject<StagesTreeAddMarksAction>(null);
}
