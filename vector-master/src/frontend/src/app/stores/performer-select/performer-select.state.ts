import { Injectable } from '@angular/core';
import { VOID } from '@app/constants';
import { PerformerTeamModel } from '@app/declarations/models/performer-team.model';
import { PerformerUserModel } from '@app/declarations/models/performer-user.model';
import { mapToVoid } from '@app/functions';
import { PlanningRequestsService } from '@app/services';
import { Action, State, StateContext } from '@ngxs/store';
import { Observable, of } from 'rxjs';
import { tap } from 'rxjs/operators';

import { PerformerSelectActions } from './performer-select.actions';

@State<PerformerTeamModel[]>({
  name: 'PerformerSelect',
  defaults: null
})
@Injectable()
export class PerformerSelectState {
  constructor(private readonly planningRequestsService: PlanningRequestsService) {}

  @Action(PerformerSelectActions.SetInitialState)
  public setInitialState(
    context: StateContext<PerformerTeamModel[]>,
    actionPayload: PerformerSelectActions.SetInitialState
  ): Observable<void> {
    return this.planningRequestsService.getAvailableUsers(actionPayload.stageMarkId, actionPayload.duration).pipe(
      tap((performerTeams: PerformerTeamModel[]) => {
        const filteredperformerTeams: PerformerTeamModel[] = performerTeams.map((team: PerformerTeamModel) => {
          return {
            ...team,
            users: team.users.filter((user: PerformerUserModel) => user.userId !== actionPayload.currentPerformerId)
          };
        });

        context.setState(filteredperformerTeams);
      }),
      mapToVoid()
    );
  }

  @Action(PerformerSelectActions.Clear)
  public clear(context: StateContext<PerformerTeamModel[]>): Observable<void> {
    context.setState(null);

    return of(VOID);
  }
}
