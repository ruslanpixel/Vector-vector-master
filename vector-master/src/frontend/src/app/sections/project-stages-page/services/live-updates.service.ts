import { Injectable, OnDestroy } from '@angular/core';
import { ProjectEconomicDataModel, StageEconomicDataModel } from '@app/declarations';
import { isNullOrUndefined } from '@app/functions';
import { createHubConnection, fromHubEndpoint } from '@app/functions/signalr.function';
import { SelectedProjectService } from '@app/services/selected-project.service';
import { SelectedStageService } from '@app/services/selected-stage.service';
import { HubConnection } from '@aspnet/signalr';
import { environment } from '@environment';
import { combineLatest, Observable, Subject } from 'rxjs';
import { bufferCount, map, mapTo, share, shareReplay, startWith, switchMap, takeUntil, tap } from 'rxjs/operators';

interface ProjectLiveUpdate {
  projectId: string;
  economicData: ProjectEconomicDataModel;
}

interface StageLiveUpdate {
  stageId: string;
  economicData: StageEconomicDataModel;
}

interface Change {
  oldState: string;
  newState: string;
}

@Injectable()
/** @deprecated remove with old project pages */
export class LiveUpdatesService implements OnDestroy {
  private readonly unsubscribe$: Subject<void> = new Subject();

  public projectUpdate$: Observable<ProjectEconomicDataModel>;
  public stageUpdate$: Observable<StageEconomicDataModel>;
  public dataUpdated$: Observable<void>;

  constructor(
    private readonly selectedProjectService: SelectedProjectService,
    private readonly selectedStageService: SelectedStageService
  ) {
    this.createProjectLiveData();
    this.createStageLiveData();

    this.dataUpdated$ = this.stageUpdate$.pipe(takeUntil(this.unsubscribe$), mapTo(void 0), share());
  }

  public ngOnDestroy(): void {
    this.unsubscribe$.next();
    this.unsubscribe$.complete();
  }

  private createProjectLiveData(): void {
    const projectConnection$: Observable<HubConnection> = createHubConnection(
      `${environment.apiPrefix}/hubs/projects`
    ).pipe(takeUntil(this.unsubscribe$));

    this.projectUpdate$ = combineLatest([projectConnection$, this.selectedProjectService.selectedProjectId$]).pipe(
      takeUntil(this.unsubscribe$),
      tap(([connection, projectId]) => connection.send('Subscribe', projectId)),
      map(([connection]) => connection),
      switchMap(connection => fromHubEndpoint<ProjectLiveUpdate>(connection, 'ProjectUpdated')),
      map(update => update.economicData),
      shareReplay(1)
    );
  }

  private createStageLiveData(): void {
    const stageConnection$: Observable<HubConnection> = createHubConnection(
      `${environment.apiPrefix}/hubs/stages`
    ).pipe(takeUntil(this.unsubscribe$), shareReplay(1));

    const selectedStageIdChanges$: Observable<Change> = this.selectedStageService.selectedStageId$.pipe(
      startWith(null),
      takeUntil(this.unsubscribe$),
      bufferCount(2, 1),
      map(([oldState, newState]) => ({
        oldState,
        newState
      }))
    );

    this.stageUpdate$ = combineLatest([stageConnection$, selectedStageIdChanges$]).pipe(
      takeUntil(this.unsubscribe$),
      tap(([connection, change]) => {
        if (isNullOrUndefined(change.oldState)) {
          connection.send('Unsubscribe', change.oldState);
        }

        connection.send('Subscribe', change.newState);
      }),
      map(([connection]) => connection),
      switchMap(connection => fromHubEndpoint<StageLiveUpdate>(connection, 'StageUpdated')),
      map(update => update.economicData),
      shareReplay(1)
    );
  }
}
