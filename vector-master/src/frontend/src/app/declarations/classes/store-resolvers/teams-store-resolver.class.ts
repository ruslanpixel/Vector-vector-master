import { TeamShortModel } from '@app/declarations/models';
import { isNullOrUndefined } from '@app/functions';
import { TeamsActions, TeamsState } from '@app/stores';
import { Observable, throwError } from 'rxjs';

import { StoreResolver } from '../abstract';

export class TeamsStoreResolver extends StoreResolver<TeamShortModel[]> {
  protected select(): Observable<TeamShortModel[]> {
    return this.store.select(TeamsState);
  }

  protected dispatch(): Observable<void> {
    return this.store.dispatch(new TeamsActions.GetAll());
  }

  protected dataIsEmpty(data: TeamShortModel[]): boolean {
    return isNullOrUndefined(data);
  }

  protected onSuccess(): void {
    // not implemented
  }

  protected onError(error: unknown): Observable<never> {
    return throwError(error);
  }
}
