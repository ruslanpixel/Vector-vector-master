import { Injectable } from '@angular/core';
import { VOID } from '@app/constants';
import { MarkDetailModel, MarkModel } from '@app/declarations';
import { createFakeId, isFakeId, mapToVoid, tapError } from '@app/functions';
import { AlertService, MarksRequestsService } from '@app/services';
import { Action, State, StateContext } from '@ngxs/store';
import { Observable, of } from 'rxjs';
import { tap } from 'rxjs/operators';

import { CurrentMarkActions } from '../current-mark';
import { MarksTreeActions } from '../marks-tree';
import { MarkEditorActions } from './mark-editor.actions';

@State<MarkModel>({
  name: 'EditMark',
  defaults: null
})
@Injectable()
export class MarkEditorState {
  constructor(
    private readonly marksRequestsService: MarksRequestsService,
    private readonly alertService: AlertService
  ) {}

  @Action(MarkEditorActions.SetNewMark)
  public setNewMark(context: StateContext<MarkModel>, actionPayload: MarkEditorActions.SetNewMark): Observable<void> {
    context.setState({
      id: createFakeId(),
      folderId: actionPayload.folderId,
      title: '',
      description: '',
      teamIds: []
    });
    return of(VOID);
  }

  @Action(MarkEditorActions.GetMark)
  public getMark(context: StateContext<MarkModel>, actionPayload: MarkEditorActions.GetMark): Observable<void> {
    return this.marksRequestsService.get(actionPayload.markId).pipe(
      tap((mark: MarkDetailModel) => {
        context.setState({
          id: mark.id,
          folderId: mark.folderId,
          title: mark.title,
          description: mark.description,
          teamIds: mark.teamIds
        });
      }),
      mapToVoid()
    );
  }

  @Action(MarkEditorActions.Save)
  public save(context: StateContext<MarkModel>, actionPayload: MarkEditorActions.Save): Observable<void> {
    const mark: MarkModel = context.getState();
    const updatedMark: MarkModel = {
      ...mark,
      ...actionPayload.formData
    };
    const isCreatingMode: boolean = isFakeId(updatedMark.id);
    if (isCreatingMode) {
      context.dispatch(new MarksTreeActions.AddMark(updatedMark));
      return this.marksRequestsService.post(updatedMark).pipe(
        tapError(() => {
          this.alertService.error('Не удалось создать марку');
          context.dispatch(new MarksTreeActions.DeleteMark(updatedMark.id));
        }),
        tap((backendMark: MarkModel) => {
          context.dispatch(
            new MarksTreeActions.UpdateMark(updatedMark.id, {
              id: backendMark.id
            })
          );
        }),
        mapToVoid()
      );
    }
    const fakeId: string = createFakeId();
    context.dispatch(
      new MarksTreeActions.UpdateMark(mark.id, {
        ...updatedMark,
        id: fakeId
      })
    );
    return this.marksRequestsService.put(mark.id, updatedMark).pipe(
      tapError(() => {
        this.alertService.error('Не удалось создать марку');
        context.dispatch(
          new MarksTreeActions.UpdateMark(fakeId, {
            ...mark
          })
        );
      }),
      tap(() => {
        context.dispatch([
          new MarksTreeActions.UpdateMark(fakeId, {
            id: mark.id
          }),
          new CurrentMarkActions.Update(mark.id, {
            teamIds: updatedMark.teamIds
          })
        ]);
      }),
      mapToVoid()
    );
  }
}
