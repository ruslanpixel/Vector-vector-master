import { ChangeDetectionStrategy, Component, OnDestroy } from '@angular/core';
import { Reducer, TeamShortModel, UserShortModel } from '@app/declarations';
import { notNil } from '@app/functions/rxjs-operators/not-nil';
import { requestWrapper } from '@app/functions/rxjs-operators/request-wrapper';
import { AlertService, TeamsRequestsService } from '@app/services';
import { TeamsState, UsersState } from '@app/stores';
import { TeamsActions } from '@app/stores/teams/teams.actions';
import { Store } from '@ngxs/store';
import { BehaviorSubject, forkJoin, merge, Observable, Subject } from 'rxjs';
import { catchError, first, map, scan, shareReplay, switchMap, tap, withLatestFrom } from 'rxjs/operators';

@Component({
  selector: 'app-admin-panel-teams-page',
  templateUrl: './admin-panel-teams-page.component.html',
  styleUrls: ['./admin-panel-teams-page.component.scss'],
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class AdminPanelTeamsPageComponent implements OnDestroy {
  public readonly teams$: Observable<TeamShortModel[]> = this.store.select(TeamsState);
  public readonly users$: Observable<UserShortModel[]> = this.store.select(UsersState);

  public readonly selectedTeam$: BehaviorSubject<TeamShortModel> = new BehaviorSubject<TeamShortModel>(null);
  public teamUsers$: Observable<UserShortModel[]>;

  public readonly isLoading$: BehaviorSubject<boolean> = new BehaviorSubject<boolean>(true);

  private readonly unsubscribe$: Subject<void> = new Subject<void>();
  private readonly teamUsersActions$: Subject<Reducer<UserShortModel[]>> = new Subject<Reducer<UserShortModel[]>>();

  constructor(
    private readonly teamsRequestsService: TeamsRequestsService,
    private readonly alertService: AlertService,
    private readonly store: Store
  ) {
    const teamUsersOriginal$: Observable<Reducer<UserShortModel[]>> = this.selectedTeam$.pipe(
      notNil(),
      tap(() => this.isLoading$.next(true)),
      switchMap(team => requestWrapper(this.teamsRequestsService.getUsers(team.id))),
      withLatestFrom(this.users$),
      map(([userIds, users]) => userIds.map(userId => users.find(user => user.id === userId))),
      map(users => (_: UserShortModel[]): UserShortModel[] => users),
      tap(() => this.isLoading$.next(false))
    );

    this.teamUsers$ = merge(teamUsersOriginal$, this.teamUsersActions$).pipe(
      scan((storage: UserShortModel[], reducer: Reducer<UserShortModel[]>): UserShortModel[] => reducer(storage), []),
      shareReplay(1)
    );
  }

  public selectTeamHandler(team: TeamShortModel): void {
    this.selectedTeam$.next(team);
  }

  public createTeamHandler(team: TeamShortModel): void {
    this.store.dispatch(new TeamsActions.AddTeam(team));
  }

  public updateTeamHandler(team: TeamShortModel): void {
    this.store.dispatch(new TeamsActions.UpdateTeam(team));
  }

  public attachEmployeeHandler(userIds: string[]): void {
    forkJoin([this.selectedTeam$.pipe(first()), this.users$.pipe(first()), this.teamUsers$.pipe(first())])
      .pipe(
        switchMap(([team, users, teamUsers]) => {
          const savedTeamUsers: UserShortModel[] = teamUsers.map(teamUser => ({ ...teamUser }));
          this.teamUsersActions$.next((_: UserShortModel[]) => {
            return userIds.map(userId => users.find(user => user.id === userId));
          });
          this.store.dispatch(new TeamsActions.UpdateTeam({ ...team, usersCount: userIds.length }));
          return this.teamsRequestsService.putUsers(team.id, userIds).pipe(
            catchError(() => {
              this.teamUsersActions$.next((_: UserShortModel[]) => savedTeamUsers);
              this.store.dispatch(new TeamsActions.UpdateTeam({ ...team, usersCount: savedTeamUsers.length }));
              throw 'Не удалось изменить состав' as string;
            })
          );
        })
      )
      .subscribe({
        error: (message: string): void => {
          this.alertService.error(message);
        }
      });
  }

  public ngOnDestroy(): void {
    this.unsubscribe$.next();
    this.unsubscribe$.complete();
  }
}
