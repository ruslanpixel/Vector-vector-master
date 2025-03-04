import { Injectable } from '@angular/core';
import { VOID } from '@app/constants';
import { DocumentInfoModel, StageMarkDetailUpdateModel, UpdateStageMarkStatus } from '@app/declarations';
import { UpdateMarkTeamsAndDate } from '@app/declarations/interfaces/update-mark-teams-and-date.interface';
import { StageMarkDetailModel } from '@app/declarations/models/stage-mark-detail.model';
import { tapError } from '@app/functions';
import { AlertService, StageMarksRequestsService } from '@app/services';
import { WorkingGroupUpdateDataService } from '@app/services/working-group-update-data.service';
import { Action, State, StateContext } from '@ngxs/store';
import { Observable, of } from 'rxjs';
import { switchMap, tap } from 'rxjs/operators';

import { PlanningLegendActions } from '../planning-legend';
import { StageMarkDetailActions } from './stage-mark-detail.actions';

@State<StageMarkDetailModel>({
  name: 'StageMarkDetail',
  defaults: null
})
@Injectable()
export class StageMarkDetailState {
  constructor(
    private readonly alertService: AlertService,
    private readonly stageMarksRequestsService: StageMarksRequestsService,
    private readonly workingGroupUpdateDataService: WorkingGroupUpdateDataService
  ) {}

  @Action(StageMarkDetailActions.GetById)
  public getDetails(
    context: StateContext<StageMarkDetailModel>,
    actionPayload: StageMarkDetailActions.GetById
  ): Observable<void> {
    this.stageMarksRequestsService
      .get(actionPayload.stageMarkId)
      .subscribe((stageMarkDetail: StageMarkDetailModel) => context.setState(stageMarkDetail));

    return of(VOID);
  }

  @Action(StageMarkDetailActions.Clear)
  public clear(context: StateContext<StageMarkDetailModel>): Observable<void> {
    context.setState(null);
    return of(VOID);
  }

  @Action(StageMarkDetailActions.AddDocument)
  public addDocument(
    context: StateContext<StageMarkDetailModel>,
    actionPayload: StageMarkDetailActions.AddDocument
  ): Observable<void> {
    const currentState: StageMarkDetailModel = context.getState();
    const updatedDocuments: DocumentInfoModel[] = [...currentState.documents, actionPayload.document];
    const updatedStageMark: StageMarkDetailModel = { ...currentState, documents: updatedDocuments };

    context.setState(updatedStageMark);

    return of(VOID);
  }

  @Action(StageMarkDetailActions.RemoveDocumentById)
  public removeDocumentById(
    context: StateContext<StageMarkDetailModel>,
    actionPayload: StageMarkDetailActions.RemoveDocumentById
  ): Observable<void> {
    const currentState: StageMarkDetailModel = context.getState();
    const filteredCurrentDocuments: DocumentInfoModel[] = currentState.documents.filter(
      (document: DocumentInfoModel) => document.id !== actionPayload.documentId
    );
    const updatedStageMark: StageMarkDetailModel = { ...currentState, documents: filteredCurrentDocuments };

    context.setState(updatedStageMark);

    return of(VOID);
  }

  @Action(StageMarkDetailActions.UpdateTeams)
  public updateTeams(
    context: StateContext<StageMarkDetailModel>,
    actionPayload: StageMarkDetailActions.UpdateTeams
  ): Observable<void> {
    context.patchState({ teamIds: actionPayload.teamIds });

    return of(VOID);
  }

  @Action(StageMarkDetailActions.UpdateStatus)
  public updateStatus(
    context: StateContext<StageMarkDetailModel>,
    actionPayload: StageMarkDetailActions.UpdateStatus
  ): Observable<void> {
    const currentState: StageMarkDetailModel = context.getState();
    context.patchState({ status: actionPayload.status });

    return this.stageMarksRequestsService.postStatus(currentState.id, actionPayload.status).pipe(
      tapError(() => {
        context.setState(currentState);
        this.alertService.error('Не удалось изменить статус');
      }),
      tap(() => {
        const updateStageMarkStatus: UpdateStageMarkStatus = {
          stageMarkId: currentState.id,
          status: actionPayload.status
        };
        this.workingGroupUpdateDataService.updateStageMarkStatus$.next(updateStageMarkStatus);
      }),
      switchMap(() =>
        context.dispatch(new PlanningLegendActions.UpdateStageMarkStatus(currentState.id, actionPayload.status))
      )
    );
  }

  @Action(StageMarkDetailActions.UpdateDescriptionDateRange)
  public updateDescriptionAndDateRange(
    context: StateContext<StageMarkDetailModel>,
    actionPayload: StageMarkDetailActions.UpdateDescriptionDateRange
  ): Observable<void> {
    context.patchState({
      description: actionPayload.description,
      dateRange: actionPayload.dateRange
    });

    return of(VOID);
  }

  @Action(StageMarkDetailActions.UpdateLabor)
  public updateLabor(
    context: StateContext<StageMarkDetailModel>,
    actionPayload: StageMarkDetailActions.UpdateLabor
  ): Observable<void> {
    context.patchState({
      labor: actionPayload.labor
    });

    return of(VOID);
  }

  @Action(StageMarkDetailActions.SaveAndClearState)
  public saveAndClearState(context: StateContext<StageMarkDetailModel>): Observable<void> {
    const currentState: StageMarkDetailModel = context.getState();
    const updatedStageMark: StageMarkDetailUpdateModel = {
      dateRange: currentState.dateRange,
      description: currentState.description,
      documents: currentState.documents,
      teamIds: currentState.teamIds
    };

    return this.stageMarksRequestsService.put(currentState.id, updatedStageMark).pipe(
      tapError(() => {
        context.setState(currentState);
        this.alertService.error('Не удалось сохранить изменения');
      }),
      tap(() => {
        const updateMarkTeamsAndDate: UpdateMarkTeamsAndDate = {
          id: currentState.id,
          teamIds: currentState.teamIds,
          markDateRange: { dateRange: currentState.dateRange }
        };
        this.workingGroupUpdateDataService.updateMarkTeamsAndDate$.next(updateMarkTeamsAndDate);
      }),
      switchMap(() => context.dispatch(new StageMarkDetailActions.Clear()))
    );
  }
}
