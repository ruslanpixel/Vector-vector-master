import { Injectable } from '@angular/core';
import { Subject } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
/** @deprecated remove with old project pages */
export class StagesTreeActsUpdatesService {
  public documentsUpdates$: Subject<number> = new Subject<number>();
  public incomesUpdates$: Subject<number> = new Subject<number>();
  public expensesUpdates$: Subject<number> = new Subject<number>();
}
