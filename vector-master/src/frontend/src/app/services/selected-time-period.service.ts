import { Injectable } from '@angular/core';
import { addMonths, endOfToday, startOfToday } from 'date-fns';
import { BehaviorSubject } from 'rxjs';

import { Duration } from '../declarations/interfaces/duration.interface';

@Injectable({
  providedIn: 'root'
})
export class SelectedTimePeriodService {
  public readonly timePeriod$: BehaviorSubject<Duration> = new BehaviorSubject({
    start: startOfToday(),
    end: addMonths(endOfToday(), 1)
  });

  public setTimePeriod(timePeriod: Duration): void {
    this.timePeriod$.next(timePeriod);
  }
}
