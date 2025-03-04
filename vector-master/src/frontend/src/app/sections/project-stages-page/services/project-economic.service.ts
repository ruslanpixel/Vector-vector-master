import { Injectable, OnDestroy } from '@angular/core';
import { ProjectEconomicDataModel } from '@app/declarations';
import { ProjectsRequestsService } from '@app/services';
import { SelectedProjectService } from '@app/services/selected-project.service';
import { merge, Observable, of, Subject } from 'rxjs';
import { first, shareReplay, switchMap, takeUntil } from 'rxjs/operators';

import { LiveUpdatesService } from './live-updates.service';

@Injectable()
/** @deprecated remove with old project pages */
export class ProjectEconomicService implements OnDestroy {
  private readonly unsubscribe$: Subject<void> = new Subject();

  public economicData$: Observable<ProjectEconomicDataModel>;

  constructor(
    private readonly selectedProjectService: SelectedProjectService,
    private readonly projectsRequestsService: ProjectsRequestsService,
    private readonly liveUpdatesService: LiveUpdatesService
  ) {
    const initialRequest: Observable<ProjectEconomicDataModel> = this.selectedProjectService.selectedProjectId$.pipe(
      first(),
      switchMap(id => this.projectsRequestsService.getEconomicData(id))
    );

    this.economicData$ = merge(initialRequest, this.liveUpdatesService.projectUpdate$).pipe(
      takeUntil(this.unsubscribe$),
      switchMap(result => (result === null ? initialRequest : of(result))),
      shareReplay(1)
    );
  }

  public async ngOnDestroy(): Promise<void> {
    this.unsubscribe$.next();
    this.unsubscribe$.complete();
  }
}
