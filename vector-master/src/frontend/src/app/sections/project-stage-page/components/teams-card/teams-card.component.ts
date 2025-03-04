import { ChangeDetectionStrategy, Component, OnDestroy } from '@angular/core';
import { Router } from '@angular/router';
import { WorkingGroupTeamModel } from '@app/declarations';
import { repeatLastValueWhen } from '@app/functions/rxjs-operators/repeat-last-value-when';
import { StagesRequestsService } from '@app/services';
import { AddingStageMarksManyService } from '@app/services/adding-stage-marks-many.service';
import { SelectedProjectService } from '@app/services/selected-project.service';
import { SelectedStageService } from '@app/services/selected-stage.service';
import { WorkingGroupDataService } from '@app/services/working-group-data.service';
import { BehaviorSubject, forkJoin, merge, Observable, Subject } from 'rxjs';
import { mapTo, repeatWhen, shareReplay, switchMap, take, takeUntil, tap } from 'rxjs/operators';

@Component({
  selector: 'app-teams-card',
  templateUrl: './teams-card.component.html',
  styleUrls: ['./teams-card.component.scss'],
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class TeamsCardComponent implements OnDestroy {
  public readonly workingGroupTeams$: Observable<WorkingGroupTeamModel[]>;
  public readonly isLoading$: BehaviorSubject<boolean> = new BehaviorSubject<boolean>(true);
  public readonly isEmpty$: BehaviorSubject<boolean> = new BehaviorSubject<boolean>(true);
  public readonly reload$: Subject<void> = new Subject<void>();

  private readonly unsubscribe$: Subject<void> = new Subject<void>();

  constructor(
    private readonly selectedProjectService: SelectedProjectService,
    private readonly stagesRequestsService: StagesRequestsService,
    private readonly selectedStageService: SelectedStageService,
    private readonly workingGroupDataService: WorkingGroupDataService,
    private readonly addingStageMarksManyService: AddingStageMarksManyService,
    private readonly router: Router
  ) {
    const reloadTeams$: Observable<any> = merge(
      this.addingStageMarksManyService.addedMarks$,
      this.selectedStageService.reloadTeams$
    ).pipe(mapTo(void 0));

    this.workingGroupTeams$ = this.selectedStageService.selectedStageId$.pipe(
      takeUntil(this.unsubscribe$),
      repeatLastValueWhen(reloadTeams$),
      tap(() => this.isLoading$.next(true)),
      switchMap(selectedStageId => this.stagesRequestsService.getWorkingGroupByTeams(selectedStageId)),
      tap(() => this.isLoading$.next(false)),
      tap(workGroupTeams => this.isEmpty$.next(workGroupTeams.length === 0)),
      repeatWhen(() => this.reload$),
      shareReplay(1)
    );
  }

  public setFilterMarksValues(markId: string): void {
    this.workingGroupDataService.filterMarksValues$.next(
      new Set<string>([markId])
    );
    this.openWorkingGroupByMarks();
  }

  public setFilterTeamsValues(teamId: string): void {
    this.workingGroupDataService.filterTeamsValues$.next(
      new Set<string>([teamId])
    );
    this.openWorkingGroupByMarks();
  }

  public openWorkingGroupByMarks(): void {
    forkJoin([
      this.selectedProjectService.selectedProjectId$.pipe(take(1)),
      this.selectedStageService.selectedStageId$.pipe(take(1))
    ]).subscribe(([selectedProjectId, selectedStageId]: [string, string]) => {
      this.router.navigate([`/projects/${selectedProjectId}/stages/${selectedStageId}/working-group`]);
    });
  }

  public ngOnDestroy(): void {
    this.unsubscribe$.next();
    this.unsubscribe$.complete();
  }
}
