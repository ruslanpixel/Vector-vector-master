import { CounterPartModel } from '@app/declarations/models';
import { isNullOrUndefined } from '@app/functions';
import { CounterpartiesActions, CounterpartiesState } from '@app/stores/counterparties';
import { Observable, throwError } from 'rxjs';

import { StoreResolver } from '../abstract';

export class CounterpartiesStoreResolver extends StoreResolver<CounterPartModel[]> {
  protected select(): Observable<CounterPartModel[]> {
    return this.store.select(CounterpartiesState);
  }

  protected dispatch(): Observable<void> {
    return this.store.dispatch(new CounterpartiesActions.GetAll());
  }

  protected dataIsEmpty(data: CounterPartModel[]): boolean {
    return isNullOrUndefined(data);
  }

  protected onSuccess(): void {
    // not implemented
  }

  protected onError(error: unknown): Observable<never> {
    return throwError(error);
  }
}
