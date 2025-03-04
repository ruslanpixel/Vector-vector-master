import { UserShortModel } from '@app/declarations/models';
import { isNullOrUndefined } from '@app/functions';
import { UsersActions, UsersState } from '@app/stores/users';
import { Observable, throwError } from 'rxjs';

import { StoreResolver } from '../abstract';

export class UsersStoreResolver extends StoreResolver<UserShortModel[]> {
  protected select(): Observable<UserShortModel[]> {
    return this.store.select(UsersState);
  }

  protected dispatch(): Observable<void> {
    return this.store.dispatch(new UsersActions.GetAll());
  }

  protected dataIsEmpty(data: UserShortModel[]): boolean {
    return isNullOrUndefined(data);
  }

  protected onSuccess(): void {
    // not implemented
  }

  protected onError(error: unknown): Observable<never> {
    return throwError(error);
  }
}
