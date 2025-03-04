import { Injectable, OnDestroy } from '@angular/core';
import { ProjectsFilterModel } from '@app/declarations';
import { isNullOrUndefined } from '@app/functions/is-null-or-undefined.function';
import { BehaviorSubject, Subject } from 'rxjs';

@Injectable()
/** @deprecated remove with old project pages */
export class ProjectsFilterService implements OnDestroy {
  public data: ProjectsFilterModel;
  public searchValue$: BehaviorSubject<string> = new BehaviorSubject<string>('');

  private readonly sessionStorageFilterValuesKey: string = 'projects-page-filter-values';
  private readonly unsubscribe$: Subject<void> = new Subject<void>();

  constructor() {
    this.data = this.parseSessionStorageValue();
  }

  public ngOnDestroy(): void {
    this.unsubscribe$.next();
    this.unsubscribe$.complete();
  }

  public setSessionStorage(filterData: ProjectsFilterModel): void {
    sessionStorage.setItem(this.sessionStorageFilterValuesKey, JSON.stringify(filterData));
  }

  private parseSessionStorageValue(): ProjectsFilterModel {
    const defaultValue: ProjectsFilterModel = {
      search: null,
      counterPart: null,
      projectManager: null
    };

    const storageFilterValues: string = sessionStorage.getItem(this.sessionStorageFilterValuesKey);
    if (!isNullOrUndefined(storageFilterValues)) {
      try {
        return JSON.parse(storageFilterValues) as ProjectsFilterModel;
      } catch {
        return defaultValue;
      }
    }
    return defaultValue;
  }
}
