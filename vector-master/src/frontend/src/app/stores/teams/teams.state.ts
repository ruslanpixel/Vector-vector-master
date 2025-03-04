import { Injectable } from '@angular/core';
import { VOID } from '@app/constants';
import { TeamShortModel } from '@app/declarations';
import { createFakeId, mapToVoid, tapError } from '@app/functions';
import { AlertService } from '@app/services/alert.service';
import { TeamsRequestsService } from '@app/services/requests/teams-requests.service';
import { Action, createSelector, State, StateContext } from '@ngxs/store';
import { Observable } from 'rxjs';
import { map, tap } from 'rxjs/operators';

import { TeamsActions } from './teams.actions';

@State<TeamShortModel[]>({
  name: 'Teams',
  defaults: null
})
@Injectable()
export class TeamsState {
  constructor(
    private readonly teamsRequestsService: TeamsRequestsService,
    private readonly alertService: AlertService
  ) {}

  @Action(TeamsActions.GetAll)
  public getAll(context: StateContext<TeamShortModel[]>): Observable<void> {
    return this.teamsRequestsService.getAllShort().pipe(
      map((teams: TeamShortModel[]) => {
        context.setState(teams);
        return VOID;
      })
    );
  }

  @Action(TeamsActions.AddTeam)
  public addTeam(context: StateContext<TeamShortModel[]>, actionPayload: TeamsActions.AddTeam): Observable<void> {
    const currentState: TeamShortModel[] = context.getState();
    const fakeId: string = createFakeId();
    const newTeamWithFakeId: TeamShortModel = { ...actionPayload.team, id: fakeId };
    const updatedState: TeamShortModel[] = [...currentState, newTeamWithFakeId];

    context.setState(updatedState);

    return this.teamsRequestsService.post(newTeamWithFakeId).pipe(
      tapError(() => {
        this.alertService.error('Не удалось создать подразделение');
        context.setState(currentState);
      }),
      tap((backendTeam: TeamShortModel) => {
        const updatedTeams: TeamShortModel[] = TeamsState.modifyTeamById(updatedState, backendTeam, fakeId);
        context.setState(updatedTeams);
      }),
      mapToVoid()
    );
  }

  @Action(TeamsActions.UpdateTeam)
  public updateTeam(context: StateContext<TeamShortModel[]>, actionPayload: TeamsActions.UpdateTeam): Observable<void> {
    const currentState: TeamShortModel[] = context.getState();
    const updatedTeams: TeamShortModel[] = TeamsState.modifyTeamById(
      currentState,
      actionPayload.team,
      actionPayload.team.id
    );
    context.setState(updatedTeams);

    return this.teamsRequestsService.put(actionPayload.team).pipe(
      tapError(() => {
        this.alertService.error('Не удалось изменить подразделение');
        context.setState(currentState);
      }),
      mapToVoid()
    );
  }

  public static getById(teamId: string): (teams: TeamShortModel[]) => TeamShortModel {
    return createSelector([TeamsState], (teams: TeamShortModel[]) =>
      teams.find((team: TeamShortModel) => team.id === teamId)
    );
  }

  private static modifyTeamById(
    currentTeams: TeamShortModel[],
    teamToUpdate: TeamShortModel,
    targetId: string
  ): TeamShortModel[] {
    const updatedTeams: TeamShortModel[] = currentTeams.map((team: TeamShortModel) => {
      if (team.id === targetId) {
        return { ...team, ...teamToUpdate };
      }
      return team;
    });
    return updatedTeams;
  }
}
