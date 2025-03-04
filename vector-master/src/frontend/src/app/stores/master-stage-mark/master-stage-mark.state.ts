import { Injectable } from '@angular/core';
import { VOID } from '@app/constants';
import { ProjectModel, StageModel } from '@app/declarations';
import { MasterStageMarkCurrentMarkModel } from '@app/declarations/models/master-stage-mark-current-mark.model';
import { MasterStageMarkModel } from '@app/declarations/models/master-stage-mark.model';
import { mapToVoid } from '@app/functions';
import { Action, State, StateContext, Store } from '@ngxs/store';
import { forkJoin, Observable, of } from 'rxjs';
import { tap } from 'rxjs/operators';

import { CurrentProjectState } from '../current-project/current-project.state';
import { CurrentStageState } from '../current-stage/current-stage.state';
import { MasterStageMarkActions } from './master-stage-mark.actions';

@State<MasterStageMarkModel>({
  name: 'MasterStageMarkState',
  defaults: null
})
@Injectable()
export class MasterStageMarkState {
  constructor(private readonly store: Store) {}

  @Action(MasterStageMarkActions.SetInitialState)
  public setInitialState(context: StateContext<MasterStageMarkModel>): Observable<void> {
    return forkJoin([this.store.selectOnce(CurrentProjectState), this.store.selectOnce(CurrentStageState)]).pipe(
      tap(([currentProject, currentStage]: [ProjectModel, StageModel]) => {
        const masterStageMark: MasterStageMarkModel = {
          projectId: currentProject?.id,
          stageId: currentStage?.id,
          marks: []
        };
        context.setState(masterStageMark);
      }),
      mapToVoid()
    );
  }

  @Action(MasterStageMarkActions.SetProjectId)
  public setProjectId(
    context: StateContext<MasterStageMarkModel>,
    actionPayload: MasterStageMarkActions.SetProjectId
  ): Observable<void> {
    const masterStageMark: MasterStageMarkModel = {
      projectId: actionPayload.projectId,
      stageId: null,
      marks: []
    };
    context.setState(masterStageMark);

    return of(VOID);
  }

  @Action(MasterStageMarkActions.SetStageId)
  public setStageId(
    context: StateContext<MasterStageMarkModel>,
    actionPayload: MasterStageMarkActions.SetStageId
  ): Observable<void> {
    context.patchState({ stageId: actionPayload.stageId, marks: [] });

    return of(VOID);
  }

  @Action(MasterStageMarkActions.ToggleMarks)
  public toggleMarks(
    context: StateContext<MasterStageMarkModel>,
    actionPayload: MasterStageMarkActions.ToggleMarks
  ): Observable<void> {
    const currentState: MasterStageMarkModel = context.getState();
    const currentMarks: MasterStageMarkCurrentMarkModel[] = currentState.marks;
    const markExists: boolean = currentMarks.some(
      (mark: MasterStageMarkCurrentMarkModel) => mark.markId === actionPayload.markId
    );

    if (markExists) {
      const filteredMarks: MasterStageMarkCurrentMarkModel[] = currentMarks.filter(
        (mark: MasterStageMarkCurrentMarkModel) => mark.markId !== actionPayload.markId
      );

      context.patchState({ marks: filteredMarks });
      return of(VOID);
    }
    const modifiedMarks: MasterStageMarkCurrentMarkModel[] = [
      ...currentMarks,
      {
        markName: actionPayload.markName,
        markId: actionPayload.markId,
        description: '',
        dateRange: actionPayload.dateRange,
        documents: [],
        labor: 0,
        parameters: [],
        parameterValues: []
      }
    ];
    context.patchState({ marks: modifiedMarks });

    return of(VOID);
  }

  @Action(MasterStageMarkActions.UpdateMark)
  public updateMark(
    context: StateContext<MasterStageMarkModel>,
    actionPayload: MasterStageMarkActions.UpdateMark
  ): Observable<void> {
    const currentState: MasterStageMarkModel = context.getState();
    const currentMarks: MasterStageMarkCurrentMarkModel[] = currentState.marks;

    const updatedMarks: MasterStageMarkCurrentMarkModel[] = currentMarks.map(
      (mark: MasterStageMarkCurrentMarkModel) => {
        if (mark.markId === actionPayload.updatedMark.markId) {
          return actionPayload.updatedMark;
        }
        return mark;
      }
    );

    context.patchState({ marks: updatedMarks });

    return of(VOID);
  }

  @Action(MasterStageMarkActions.Clear)
  public clear(context: StateContext<MasterStageMarkModel>): Observable<void> {
    context.setState(null);
    return of(VOID);
  }
}
