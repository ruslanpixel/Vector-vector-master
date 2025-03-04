import { RoleModel } from '@app/declarations/models';
import { isNullOrUndefined } from '@app/functions';
import { RolesActions, RolesState } from '@app/stores';
import { Observable, throwError } from 'rxjs';

import { StoreResolver } from '../abstract';

export class RolesStoreResolver extends StoreResolver<RoleModel[]> {
  protected select(): Observable<RoleModel[]> {
    return this.store.select(RolesState);
  }

  protected dispatch(): Observable<void> {
    return this.store.dispatch(new RolesActions.GetAll());
  }

  protected dataIsEmpty(data: RoleModel[]): boolean {
    return isNullOrUndefined(data);
  }

  protected onSuccess(): void {
    // not implemented
  }

  protected onError(error: unknown): Observable<never> {
    return throwError(error);
  }
}
