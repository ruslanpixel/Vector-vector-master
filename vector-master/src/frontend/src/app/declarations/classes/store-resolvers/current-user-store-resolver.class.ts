import { CurrentUserModel } from '@app/declarations/models';
import { isNullOrUndefined } from '@app/functions';
import { CurrentUserActions, CurrentUserState } from '@app/stores';
import { AuthService } from '@meistersoft/auth-client';
import { Store } from '@ngxs/store';
import { Observable, throwError } from 'rxjs';

import { StoreResolver } from '../abstract';

export class CurrentUserStoreResolver extends StoreResolver<CurrentUserModel> {
  constructor(protected readonly store: Store, protected readonly authService: AuthService) {
    super(store);
  }

  protected select(): Observable<CurrentUserModel> {
    return this.store.select(CurrentUserState);
  }

  protected dispatch(): Observable<void> {
    return this.store.dispatch(new CurrentUserActions.Get());
  }

  protected dataIsEmpty(data: CurrentUserModel): boolean {
    return isNullOrUndefined(data) || this.authService.getUserId() !== data.id;
  }

  protected onSuccess(): void {
    // not implemented
  }

  protected onError(error: unknown): Observable<never> {
    return throwError(error);
  }
}
