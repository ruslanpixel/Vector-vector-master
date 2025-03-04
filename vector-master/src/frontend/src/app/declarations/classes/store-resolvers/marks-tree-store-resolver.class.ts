import { FolderTreeModel } from '@app/declarations';
import { isNullOrUndefined } from '@app/functions';
import { MarksTreeActions, MarksTreeState } from '@app/stores/marks-tree';
import { Observable, throwError } from 'rxjs';

import { StoreResolver } from '../abstract';

export class MarksTreeStoreResolver extends StoreResolver<FolderTreeModel[]> {
  protected select(): Observable<FolderTreeModel[]> {
    return this.store.select(MarksTreeState);
  }

  protected dispatch(): Observable<void> {
    return this.store.dispatch(new MarksTreeActions.Get());
  }

  protected dataIsEmpty(data: FolderTreeModel[]): boolean {
    return isNullOrUndefined(data);
  }

  protected onSuccess(): void {
    // not implemented
  }

  protected onError(error: unknown): Observable<never> {
    return throwError(error);
  }
}
