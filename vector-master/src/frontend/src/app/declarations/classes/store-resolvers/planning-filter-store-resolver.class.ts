import { PlanningFilterModel } from '@app/declarations/models';
import { isNullOrUndefined } from '@app/functions';
import { PlanningFilterActions, PlanningFilterState } from '@app/stores/planning-filter';
import { Observable, throwError } from 'rxjs';

import { StoreResolver } from '../abstract';

export class PlanningFilterStoreResolver extends StoreResolver<PlanningFilterModel> {
  protected select(): Observable<PlanningFilterModel> {
    return this.store.select(PlanningFilterState);
  }

  protected dispatch(): Observable<void> {
    return this.store.dispatch(new PlanningFilterActions.Set());
  }

  protected dataIsEmpty(data: PlanningFilterModel): boolean {
    return isNullOrUndefined(data);
  }

  protected onSuccess(): void {
    // not implemented
  }

  protected onError(error: unknown): Observable<never> {
    return throwError(error);
  }
}
