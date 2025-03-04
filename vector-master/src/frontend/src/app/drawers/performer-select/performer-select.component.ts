import { AsyncPipe } from '@angular/common';
import { ChangeDetectionStrategy, Component, Inject } from '@angular/core';
import { PerformerUserModel } from '@app/declarations';
import { DrawerRef } from '@app/declarations/classes/common';
import { PerformerTeamModel } from '@app/declarations/models/performer-team.model';
import { isNonEmptyArray, sortByProperty, stringFilterPredicate } from '@app/functions';
import { UserAsyncPipe } from '@app/shared/pipes';
import { PerformerSelectState } from '@app/stores/performer-select/performer-select.state';
import { Store } from '@ngxs/store';
import { BehaviorSubject, combineLatest, Observable } from 'rxjs';
import { map } from 'rxjs/operators';

@Component({
  selector: 'app-performer-select',
  templateUrl: './performer-select.component.html',
  styleUrls: ['./performer-select.component.scss'],
  changeDetection: ChangeDetectionStrategy.OnPush,
  providers: [UserAsyncPipe, AsyncPipe]
})
export class PerformerSelectComponent {
  public readonly performerTeams$: Observable<PerformerTeamModel[]> = this.store.select(PerformerSelectState).pipe(
    map((performerTeams: PerformerTeamModel[]) =>
      performerTeams.map((performerTeam: PerformerTeamModel) => {
        return { ...performerTeam, users: sortByProperty(performerTeam.users, ['totalPlannedMinutes']) };
      })
    )
  );
  private readonly filterValue$: BehaviorSubject<string> = new BehaviorSubject('');

  public readonly filteredPerformerTeams$: Observable<PerformerTeamModel[]> = combineLatest([
    this.performerTeams$,
    this.filterValue$
  ]).pipe(
    map(([performerTeams, filterValue]: [PerformerTeamModel[], string]) =>
      this.filterTeams(performerTeams, filterValue)
    )
  );

  constructor(
    @Inject(DrawerRef) private readonly drawerRef: DrawerRef,
    private readonly userAsyncPipe: UserAsyncPipe,
    private readonly store: Store
  ) {}

  public close(): void {
    this.drawerRef.close();
  }

  public setFilterValue(filterValue: string): void {
    this.filterValue$.next(filterValue);
  }

  private filterTeams(performerTeams: PerformerTeamModel[], filterValue: string): PerformerTeamModel[] {
    return performerTeams.reduce((filteredTeams: PerformerTeamModel[], performerTeam: PerformerTeamModel) => {
      const filteredUsers: PerformerUserModel[] = this.filterUsers(performerTeam, filterValue);

      if (filterValue !== '' && !isNonEmptyArray(filteredUsers)) {
        return filteredTeams;
      }

      filteredTeams.push({
        ...performerTeam,
        users: filteredUsers
      });

      return filteredTeams;
    }, []);
  }

  private filterUsers(performerTeam: PerformerTeamModel, filterValue: string): PerformerUserModel[] {
    return performerTeam.users.reduce((filteredUsers: PerformerUserModel[], user: PerformerUserModel) => {
      if (filterValue !== '' && !stringFilterPredicate(filterValue, this.userAsyncPipe.transform(user.userId))) {
        return filteredUsers;
      }

      filteredUsers.push({
        ...user
      });

      return filteredUsers;
    }, []);
  }
}
