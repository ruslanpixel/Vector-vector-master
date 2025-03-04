import { RouteSnapshots } from '@app/declarations';
import { PermissionModel } from '@app/declarations/models';
import { isNullOrUndefined } from '@app/functions';
import { CurrentRoleActions, CurrentRoleState } from '@app/stores';
import { Observable, throwError } from 'rxjs';

import { StoreResolver } from '../abstract';

export class CurrentRoleStoreResolver extends StoreResolver<PermissionModel> {
  protected select(): Observable<PermissionModel> {
    return this.store.select(CurrentRoleState);
  }

  protected dispatch(snapshots: RouteSnapshots): Observable<void> {
    return this.store.dispatch(new CurrentRoleActions.Set(snapshots.activatedRoute.paramMap.get('roleId')));
  }

  protected dataIsEmpty(data: PermissionModel, snapshots: RouteSnapshots): boolean {
    return isNullOrUndefined(data) || snapshots.activatedRoute.paramMap.get('roleId') !== data.id;
  }

  protected onSuccess(): void {
    // not implemented
  }

  protected onError(error: unknown): Observable<never> {
    return throwError(error);
  }
}
