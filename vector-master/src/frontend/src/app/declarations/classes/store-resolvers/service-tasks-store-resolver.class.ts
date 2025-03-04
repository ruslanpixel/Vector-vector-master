import { ServiceTaskModel } from '@app/declarations/models';
import { isNullOrUndefined } from '@app/functions';
import { ServiceTasksActions, ServiceTasksState } from '@app/stores/service-tasks';
import { Observable, throwError } from 'rxjs';

import { StoreResolver } from '../abstract';

export class ServiceTasksStoreResolver extends StoreResolver<ServiceTaskModel[]> {
  protected select(): Observable<ServiceTaskModel[]> {
    return this.store.select(ServiceTasksState);
  }

  protected dispatch(): Observable<void> {
    return this.store.dispatch(new ServiceTasksActions.GetAll());
  }

  protected dataIsEmpty(data: ServiceTaskModel[]): boolean {
    return isNullOrUndefined(data);
  }

  protected onSuccess(): void {
    // not implemented
  }

  protected onError(error: unknown): Observable<never> {
    return throwError(error);
  }
}
