import { Injectable, OnDestroy } from '@angular/core';
import { StageEconomicDataModel, StageModel } from '@app/declarations';
import { filterNotNil } from '@app/functions';
import { LiveUpdatesService } from '@app/sections/project-stages-page/services/live-updates.service';
import { StagesRequestsService } from '@app/services';
import { SelectedStageService } from '@app/services/selected-stage.service';
import { merge, Observable, of, Subject } from 'rxjs';
import { filter, first, shareReplay, switchMap, takeUntil } from 'rxjs/operators';

@Injectable()
/** @deprecated remove with old project pages */
export class StageEconomicService implements OnDestroy {
  private readonly unsubscribe$: Subject<void> = new Subject();

  public economicData$: Observable<StageEconomicDataModel>;

  constructor(
    private readonly selectedStageService: SelectedStageService,
    private readonly stagesRequestsService: StagesRequestsService,
    private readonly liveUpdatesService: LiveUpdatesService
  ) {
    const initialRequest: Observable<StageEconomicDataModel> = this.selectedStageService.selectedStage$.pipe(
      takeUntil(this.unsubscribe$),
      filterNotNil(),
      filter((stage: StageModel) => !stage.isSpecial),
      switchMap((stage: StageModel) => this.stagesRequestsService.getEconomicData(stage.id))
    );

    this.economicData$ = merge(initialRequest, this.liveUpdatesService.stageUpdate$).pipe(
      takeUntil(this.unsubscribe$),
      switchMap(result => (result === null ? initialRequest.pipe(first()) : of(result))),
      shareReplay(1)
    );
  }

  public async ngOnDestroy(): Promise<void> {
    this.unsubscribe$.next();
    this.unsubscribe$.complete();
  }
}
