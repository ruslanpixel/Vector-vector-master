import { TaskCardsModel } from '@app/declarations/models';
import { isNullOrUndefined } from '@app/functions';
import { TaskCardsActions, TaskCardsState } from '@app/stores/task-cards';
import { Observable, throwError } from 'rxjs';

import { StoreResolver } from '../abstract';

export class TaskCardsStoreResolver extends StoreResolver<TaskCardsModel> {
  protected select(): Observable<TaskCardsModel> {
    return this.store.select(TaskCardsState);
  }

  protected dispatch(): Observable<void> {
    return this.store.dispatch(new TaskCardsActions.Get());
  }

  protected dataIsEmpty(data: TaskCardsModel): boolean {
    return isNullOrUndefined(data);
  }

  protected onSuccess(): void {
    // not implemented
  }

  protected onError(error: unknown): Observable<never> {
    return throwError(error);
  }
}
