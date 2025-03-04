import { Injectable, OnDestroy } from '@angular/core';
import { StageModel } from '@app/declarations';
import { notNil } from '@app/functions/rxjs-operators/not-nil';
import { CurrentStageState } from '@app/stores/current-stage/current-stage.state';
import { Store } from '@ngxs/store';
import { Observable, Subject } from 'rxjs';
import { distinctUntilChanged, map, shareReplay, startWith, takeUntil } from 'rxjs/operators';

@Injectable({
  providedIn: 'root'
})
/** @deprecated remove with old project pages */
export class SelectedStageService implements OnDestroy {
  private readonly unsubscribe$: Subject<void> = new Subject();

  public readonly selectedStage$: Observable<StageModel>;
  public readonly selectedStageId$: Observable<string | null>;
  public readonly selectedStageLabel$: Observable<string | null>;

  public readonly reloadTeams$: Subject<void> = new Subject<void>();

  constructor(private readonly store: Store) {
    this.selectedStage$ = this.store.select(CurrentStageState);

    this.selectedStageId$ = this.selectedStage$.pipe(
      takeUntil(this.unsubscribe$),
      notNil(),
      map(stage => stage.id),
      distinctUntilChanged(),
      startWith(null),
      shareReplay(1)
    );

    this.selectedStageLabel$ = this.selectedStage$.pipe(
      takeUntil(this.unsubscribe$),
      notNil(),
      map(planeStage => planeStage.name),
      startWith(null),
      shareReplay(1)
    );
  }

  public ngOnDestroy(): void {
    this.unsubscribe$.next();
    this.unsubscribe$.complete();
  }
}
