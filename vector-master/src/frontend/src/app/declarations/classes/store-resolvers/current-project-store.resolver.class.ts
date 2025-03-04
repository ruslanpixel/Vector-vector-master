import { RouteSnapshots } from '@app/declarations/interfaces';
import { ProjectModel } from '@app/declarations/models';
import { isNullOrUndefined } from '@app/functions';
import { LayoutErrorsService } from '@app/services';
import { CurrentProjectActions, CurrentProjectState } from '@app/stores/current-project';
import { Store } from '@ngxs/store';
import { Observable, throwError } from 'rxjs';

import { StoreResolver } from '../abstract';

export class CurrentProjectStoreResolver extends StoreResolver<ProjectModel> {
  constructor(protected readonly store: Store, private readonly layoutErrorsService: LayoutErrorsService) {
    super(store);
  }

  protected select(): Observable<ProjectModel> {
    return this.store.select(CurrentProjectState);
  }

  protected dispatch(snapshots: RouteSnapshots): Observable<void> {
    return this.store.dispatch(new CurrentProjectActions.Get(snapshots.activatedRoute.paramMap.get('projectId')));
  }

  protected dataIsEmpty(data: ProjectModel, snapshots?: RouteSnapshots): boolean {
    return isNullOrUndefined(data) || snapshots.activatedRoute.paramMap.get('projectId') !== data.id;
  }

  protected onSuccess(): void {
    // not implemented
  }

  protected onError(error: unknown): Observable<never> {
    this.layoutErrorsService.setError({
      text: 'Нет доступа к проекту',
      iconName: 'lock-closed',
      iconColor: 'error'
    });
    return throwError(error);
  }
}
