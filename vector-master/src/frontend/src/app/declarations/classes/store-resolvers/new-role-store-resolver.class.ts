import { PermissionModel } from '@app/declarations/models';
import { isFakeId, isNullOrUndefined } from '@app/functions';
import { CurrentRoleActions, CurrentRoleState } from '@app/stores';
import { Observable, throwError } from 'rxjs';

import { StoreResolver } from '../abstract';

export class NewRoleStoreResolver extends StoreResolver<PermissionModel> {
  protected select(): Observable<PermissionModel> {
    return this.store.select(CurrentRoleState);
  }

  protected dispatch(): Observable<void> {
    return this.store.dispatch(new CurrentRoleActions.SetNew());
  }

  protected dataIsEmpty(data: PermissionModel): boolean {
    return isNullOrUndefined(data) || !isFakeId(data.id);
  }

  protected onSuccess(): void {
    // not implemented
  }

  protected onError(error: unknown): Observable<never> {
    return throwError(error);
  }
}
