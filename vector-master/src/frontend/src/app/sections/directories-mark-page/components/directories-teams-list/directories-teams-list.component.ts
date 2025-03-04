import { ChangeDetectionStrategy, Component } from '@angular/core';
import { MarkDetailModel, TeamShortModel } from '@app/declarations';
import { filterNotNil, isNonEmptyArray } from '@app/functions';
import { TeamsState } from '@app/stores';
import { CurrentMarkState } from '@app/stores/current-mark/current-mark.state';
import { Store } from '@ngxs/store';
import { combineLatest, Observable } from 'rxjs';
import { map } from 'rxjs/operators';

@Component({
  selector: 'app-directories-teams-list',
  templateUrl: './directories-teams-list.component.html',
  styleUrls: ['./directories-teams-list.component.scss'],
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class DirectoriesTeamsListComponent {
  public readonly teams$: Observable<TeamShortModel[]> = combineLatest([
    this.store.select(CurrentMarkState),
    this.store.select(TeamsState).pipe(filterNotNil())
  ]).pipe(
    map(([markDetail, teams]: [MarkDetailModel, TeamShortModel[]]) =>
      teams.filter((team: TeamShortModel) => markDetail.teamIds.includes(team.id))
    )
  );

  public readonly empty$: Observable<boolean> = this.teams$.pipe(
    map((teams: TeamShortModel[]) => !isNonEmptyArray(teams))
  );

  constructor(private readonly store: Store) {}
}
