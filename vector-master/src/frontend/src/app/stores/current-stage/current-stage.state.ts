import { Injectable } from '@angular/core';
import { VOID } from '@app/constants';
import { StageModel } from '@app/declarations';
import { mapToVoid } from '@app/functions';
import { StagesRequestsService } from '@app/services/requests/stages-requests.service';
import { Action, State, StateContext } from '@ngxs/store';
import { Observable, of } from 'rxjs';
import { tap } from 'rxjs/operators';

import { CurrentStageActions } from './current-stage.actions';

@State<StageModel>({
  name: 'CurrentStage',
  defaults: null
})
@Injectable()
export class CurrentStageState {
  constructor(private readonly stagesRequestsService: StagesRequestsService) {}

  @Action(CurrentStageActions.Get)
  public get(context: StateContext<StageModel>, actionPayload: CurrentStageActions.Get): Observable<void> {
    return this.stagesRequestsService.get(actionPayload.stageId).pipe(
      tap((stage: StageModel) => {
        context.setState(stage);
      }),
      mapToVoid()
    );
  }

  @Action(CurrentStageActions.Clear)
  public claar(context: StateContext<StageModel>): Observable<void> {
    context.setState(null);
    return of(VOID);
  }
}
