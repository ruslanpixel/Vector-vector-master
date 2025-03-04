import { RouteSnapshots } from '@app/declarations/interfaces';
import { StageModel } from '@app/declarations/models';
import { isNullOrUndefined } from '@app/functions';
import { CurrentStageActions, CurrentStageState } from '@app/stores/current-stage';
import { Observable, throwError } from 'rxjs';

import { StoreResolver } from '../abstract';

export class CurrentStageStoreResolver extends StoreResolver<StageModel> {
  protected select(): Observable<StageModel> {
    return this.store.select(CurrentStageState);
  }

  protected dispatch(snapshots: RouteSnapshots): Observable<void> {
    return this.store.dispatch(new CurrentStageActions.Get(snapshots.activatedRoute.paramMap.get('stageId')));
  }

  protected dataIsEmpty(data: StageModel, snapshots?: RouteSnapshots): boolean {
    return isNullOrUndefined(data) || snapshots.activatedRoute.paramMap.get('stageId') !== data.id;
  }

  protected onSuccess(): void {
    // not implemented
  }

  protected onError(error: unknown): Observable<never> {
    return throwError(error);
  }
}
