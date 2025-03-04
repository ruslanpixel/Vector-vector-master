import { Injectable } from '@angular/core';
import { VOID } from '@app/constants';
import { DocumentInfoModel, MarkParameterModel } from '@app/declarations';
import { MasterStageMarkCurrentMarkModel } from '@app/declarations/models/master-stage-mark-current-mark.model';
import { isNonEmptyArray, mapToVoid } from '@app/functions';
import { MarksRequestsService } from '@app/services';
import { Action, State, StateContext } from '@ngxs/store';
import { Observable, of } from 'rxjs';
import { tap } from 'rxjs/operators';

import { MasterStageMarkActions } from '../master-stage-mark';
import { CurrentMasterStageMarkActions } from './current-master-stage-mark.actions';

@State<MasterStageMarkCurrentMarkModel>({
  name: 'CurrentMasterStageMark',
  defaults: null
})
@Injectable()
export class CurrentMasterStageMarkState {
  constructor(private readonly marksRequestsService: MarksRequestsService) {}
  @Action(CurrentMasterStageMarkActions.SetInitialState)
  public setInitialState(
    context: StateContext<MasterStageMarkCurrentMarkModel>,
    actionPayload: CurrentMasterStageMarkActions.SetInitialState
  ): Observable<void> {
    if (isNonEmptyArray(actionPayload.stageMark.parameters)) {
      context.setState(actionPayload.stageMark);
      return of(VOID);
    }

    return this.marksRequestsService.getParameters(actionPayload.stageMark.markId).pipe(
      tap((markParameters: MarkParameterModel[]) => {
        context.setState({ ...actionPayload.stageMark, parameters: markParameters, parameterValues: [] });
      }),
      mapToVoid()
    );
  }

  @Action(CurrentMasterStageMarkActions.Update)
  public update(
    context: StateContext<MasterStageMarkCurrentMarkModel>,
    actionPayload: CurrentMasterStageMarkActions.Update
  ): Observable<void> {
    const currentState: MasterStageMarkCurrentMarkModel = context.getState();
    const updatedStageMark: MasterStageMarkCurrentMarkModel = { ...currentState, ...actionPayload.updatedStageMark };

    context.setState(updatedStageMark);

    return context.dispatch(new MasterStageMarkActions.UpdateMark(updatedStageMark));
  }

  @Action(CurrentMasterStageMarkActions.AddDocument)
  public addDocument(
    context: StateContext<MasterStageMarkCurrentMarkModel>,
    actionPayload: CurrentMasterStageMarkActions.AddDocument
  ): Observable<void> {
    const currentState: MasterStageMarkCurrentMarkModel = context.getState();
    const updatedDocuments: DocumentInfoModel[] = [...currentState.documents, actionPayload.document];
    const updatedStageMark: MasterStageMarkCurrentMarkModel = { ...currentState, documents: updatedDocuments };

    context.setState(updatedStageMark);

    return context.dispatch(new MasterStageMarkActions.UpdateMark(updatedStageMark));
  }

  @Action(CurrentMasterStageMarkActions.RemoveDocumentById)
  public removeDocumentById(
    context: StateContext<MasterStageMarkCurrentMarkModel>,
    actionPayload: CurrentMasterStageMarkActions.RemoveDocumentById
  ): Observable<void> {
    const currentState: MasterStageMarkCurrentMarkModel = context.getState();
    const filteredCurrentDocuments: DocumentInfoModel[] = currentState.documents.filter(
      (document: DocumentInfoModel) => document.id !== actionPayload.documentId
    );
    const updatedStageMark: MasterStageMarkCurrentMarkModel = { ...currentState, documents: filteredCurrentDocuments };

    context.setState(updatedStageMark);

    return context.dispatch(new MasterStageMarkActions.UpdateMark(updatedStageMark));
  }

  @Action(CurrentMasterStageMarkActions.Reset)
  public reset(context: StateContext<MasterStageMarkCurrentMarkModel>): Observable<void> {
    context.setState(null);

    return of(VOID);
  }
}
