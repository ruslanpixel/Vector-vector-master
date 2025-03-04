import { ChangeDetectionStrategy, Component, Inject } from '@angular/core';
import { MAT_DIALOG_DATA } from '@angular/material/dialog';
import { TeamShortModel } from '@app/declarations';
import { stringFilterPredicate } from '@app/functions/string-filter-predicate.function';
import { TeamsState } from '@app/stores';
import { Store } from '@ngxs/store';
import { includes } from 'lodash';
import { BehaviorSubject, combineLatest, Observable } from 'rxjs';
import { map, tap } from 'rxjs/operators';

export interface AssignTeamsToStageDialogData {
  selectedTeamIds: string[];
  selectedTeamsMode: boolean;
}

@Component({
  selector: 'app-assign-teams-to-stage',
  templateUrl: './assign-teams-to-stage.component.html',
  styleUrls: ['./assign-teams-to-stage.component.scss'],
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class AssignTeamsToStageComponent {
  public readonly filter$: BehaviorSubject<string> = new BehaviorSubject<string>('');

  public readonly loading$: BehaviorSubject<boolean> = new BehaviorSubject<boolean>(true);
  public readonly empty$: Observable<boolean>;

  public readonly availableTeams$: Observable<TeamShortModel[]>;
  public readonly resultTeamIds: Set<string> = new Set();

  public get resultValue(): string[] {
    return Array.from(this.resultTeamIds);
  }

  constructor(
    @Inject(MAT_DIALOG_DATA) private readonly dialogData: AssignTeamsToStageDialogData,
    private readonly store: Store
  ) {
    if (this.dialogData.selectedTeamsMode) {
      this.resultTeamIds = new Set(this.dialogData.selectedTeamIds);
    }

    const allTeams$: Observable<TeamShortModel[]> = this.store.selectOnce(TeamsState).pipe(
      map(teams =>
        !this.dialogData.selectedTeamsMode
          ? teams.filter(team => !includes(this.dialogData.selectedTeamIds, team.id))
          : teams
      ),
      tap(() => this.loading$.next(false))
    );

    this.availableTeams$ = combineLatest([this.filter$, allTeams$]).pipe(
      map(([filterValue, teams]) => {
        return teams.filter(team => stringFilterPredicate(filterValue, team.name));
      })
    );

    this.empty$ = this.availableTeams$.pipe(map(teams => teams.length === 0));
  }

  public applyFilter(filter: string): void {
    this.filter$.next(filter);
  }

  public toggleTeamSelection(teamId: string): void {
    if (this.isSelected(teamId)) {
      this.resultTeamIds.delete(teamId);
    } else {
      this.resultTeamIds.add(teamId);
    }
  }

  public isSelected(teamId: string): boolean {
    return this.resultTeamIds.has(teamId);
  }
}
