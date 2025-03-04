import { Injectable, OnDestroy } from '@angular/core';
import { ProjectModel } from '@app/declarations';
import { filterNotNil } from '@app/functions';
import { AddingStageMarksManyService } from '@app/services/adding-stage-marks-many.service';
import { CurrentProjectState } from '@app/stores/current-project/current-project.state';
import { Store } from '@ngxs/store';
import { Observable, Subject } from 'rxjs';
import { map, shareReplay, takeUntil } from 'rxjs/operators';

@Injectable({
  providedIn: 'root'
})
/** @deprecated remove with old project pages */
export class SelectedProjectService implements OnDestroy {
  private readonly unsubscribe$: Subject<void> = new Subject();

  public selectedProject$: Observable<ProjectModel>;
  public selectedProjectId$: Observable<string>;
  public currency$: Observable<string>;

  constructor(
    private readonly store: Store,
    private readonly addingStageMarksManyService: AddingStageMarksManyService
  ) {
    this.selectedProject$ = this.store
      .select(CurrentProjectState)
      .pipe(takeUntil(this.unsubscribe$), filterNotNil(), shareReplay(1));

    this.selectedProjectId$ = this.selectedProject$.pipe(
      takeUntil(this.unsubscribe$),
      map(project => project.id),
      shareReplay(1)
    );

    this.currency$ = this.selectedProject$.pipe(map(project => project.currency));
  }

  public ngOnDestroy(): void {
    this.unsubscribe$.next();
    this.unsubscribe$.complete();
    this.addingStageMarksManyService.selectedProjectId$.next(null);
    this.addingStageMarksManyService.selectedStageId$.next(null);
  }
}
