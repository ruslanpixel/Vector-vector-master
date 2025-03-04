import { RouteSnapshots } from '@app/declarations/interfaces';
import { MarkDetailModel } from '@app/declarations/models';
import { isNullOrUndefined } from '@app/functions';
import { CurrentMarkActions, CurrentMarkState } from '@app/stores/current-mark';
import { Observable, throwError } from 'rxjs';

import { StoreResolver } from '../abstract';

export class CurrentMarkStoreResolver extends StoreResolver<MarkDetailModel> {
  protected select(): Observable<MarkDetailModel> {
    return this.store.select(CurrentMarkState);
  }

  protected dispatch(snapshots: RouteSnapshots): Observable<void> {
    return this.store.dispatch(new CurrentMarkActions.Get(snapshots.activatedRoute.paramMap.get('markId')));
  }

  protected dataIsEmpty(data: MarkDetailModel, snapshots?: RouteSnapshots): boolean {
    return isNullOrUndefined(data) || snapshots.activatedRoute.paramMap.get('markId') !== data.id;
  }

  protected onSuccess(): void {
    // not implemented
  }

  protected onError(error: unknown): Observable<never> {
    return throwError(error);
  }
}
