import { Injectable } from '@angular/core';
import { VOID } from '@app/constants';
import { PlanningValidFilterValuesModel } from '@app/declarations';
import { Action, State, StateContext } from '@ngxs/store';
import { Observable, of } from 'rxjs';

import { PlanningAvailableFilterValuesActions } from './planning-available-filter-values-actions';

@State<PlanningValidFilterValuesModel>({
  name: 'PlanningValidFilterValues',
  defaults: null
})
@Injectable()
export class PlanningAvailableFilterValuesState {
  @Action(PlanningAvailableFilterValuesActions.Set)
  public set(
    context: StateContext<PlanningValidFilterValuesModel>,
    actionPayload: PlanningAvailableFilterValuesActions.Set
  ): Observable<void> {
    context.setState(actionPayload.validFilterValues);
    return of(VOID);
  }

  @Action(PlanningAvailableFilterValuesActions.Clear)
  public clear(context: StateContext<PlanningValidFilterValuesModel>): Observable<void> {
    context.setState(null);
    return of(VOID);
  }
}
