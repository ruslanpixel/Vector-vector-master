import { PermissionModel } from '@app/declarations/models';
import { isNullOrUndefined } from '@app/functions';
import { PermissionsActions, PermissionsState } from '@app/stores';
import { Observable, throwError } from 'rxjs';

import { StoreResolver } from '../abstract';

export class PermissionsStoreResolver extends StoreResolver<PermissionModel[]> {
  protected select(): Observable<PermissionModel[]> {
    return this.store.select(PermissionsState);
  }

  protected dispatch(): Observable<void> {
    return this.store.dispatch(new PermissionsActions.GetAll());
  }

  protected dataIsEmpty(data: PermissionModel[]): boolean {
    return isNullOrUndefined(data);
  }

  protected onSuccess(): void {
    // not implemented
  }

  protected onError(error: unknown): Observable<never> {
    return throwError(error);
  }
}
