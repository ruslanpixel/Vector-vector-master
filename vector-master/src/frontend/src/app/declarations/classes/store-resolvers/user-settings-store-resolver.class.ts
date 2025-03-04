import { UserSettingModel } from '@app/declarations/models';
import { isNullOrUndefined } from '@app/functions';
import { UserSettingsActions, UserSettingsState } from '@app/stores';
import { Observable, throwError } from 'rxjs';

import { StoreResolver } from '../abstract';

export class UserSettingsStoreResolver extends StoreResolver<UserSettingModel[]> {
  protected select(): Observable<UserSettingModel[]> {
    return this.store.select(UserSettingsState);
  }

  protected dispatch(): Observable<void> {
    return this.store.dispatch(new UserSettingsActions.GetAll());
  }

  protected dataIsEmpty(data: UserSettingModel[]): boolean {
    return isNullOrUndefined(data);
  }

  protected onSuccess(): void {
    // not implementedd
  }

  protected onError(error: unknown): Observable<never> {
    return throwError(error);
  }
}
