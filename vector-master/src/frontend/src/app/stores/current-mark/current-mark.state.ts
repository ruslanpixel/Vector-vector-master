import { Injectable } from '@angular/core';
import { VOID } from '@app/constants';
import { CheckListModel, MarkDetailModel, PermissionName, PermissionType, TemplateTask } from '@app/declarations';
import { getPermissionString, isNullOrUndefined, mapToVoid } from '@app/functions';
import { MarksRequestsService } from '@app/services';
import { Action, createSelector, State, StateContext, Store } from '@ngxs/store';
import { Observable, of } from 'rxjs';
import { switchMap, tap, withLatestFrom } from 'rxjs/operators';

import { CurrentMarkParametersActions } from '../current-mark-parameters/current-mark-parameters.actions';
import { CurrentUserState } from '../current-user';
import { MarksTreeActions } from '../marks-tree/marks-tree.actions';
import { CurrentMarkActions } from './current-mark.actions';

@State<MarkDetailModel>({
  name: 'CurrentMark',
  defaults: null
})
@Injectable()
export class CurrentMarkState {
  constructor(private readonly store: Store, private readonly marksRequestsService: MarksRequestsService) {}

  @Action(CurrentMarkActions.Get)
  public get(context: StateContext<MarkDetailModel>, actionPayload: CurrentMarkActions.Get): Observable<void> {
    return this.marksRequestsService.get(actionPayload.markId).pipe(
      tap((mark: MarkDetailModel) => context.setState(mark)),
      withLatestFrom(
        this.store.select(
          CurrentUserState.hasTargetPermission(getPermissionString(PermissionName.MarkParameters, PermissionType.Read))
        )
      ),
      switchMap(([mark, userHasTargetPermissions]: [MarkDetailModel, boolean]) => {
        if (userHasTargetPermissions) {
          return context.dispatch(new CurrentMarkParametersActions.GetAll(mark.id));
        }
        return of(VOID);
      }),
      mapToVoid()
    );
  }

  @Action(CurrentMarkActions.Update)
  public update(context: StateContext<MarkDetailModel>, actionPayload: CurrentMarkActions.Update): Observable<void> {
    const currentState: MarkDetailModel = context.getState();
    if (currentState.id === actionPayload.markId) {
      if (
        !isNullOrUndefined(actionPayload.updatedData.templateTasks) &&
        currentState.templateTasks.length !== actionPayload.updatedData.templateTasks.length
      ) {
        switch (currentState.isPartMark) {
          case false: {
            context.dispatch(
              new MarksTreeActions.UpdateMark(currentState.id, {
                templateTasksCount: actionPayload.updatedData.templateTasks.length
              })
            );
            break;
          }
          case true:
          default: {
            context.dispatch(
              new MarksTreeActions.UpdatePartMark(currentState.id, {
                templateTasksCount: actionPayload.updatedData.templateTasks.length
              })
            );
          }
        }
      }
      context.patchState(actionPayload.updatedData);
    }
    return of(VOID);
  }

  @Action(CurrentMarkActions.Clear)
  public clear(context: StateContext<MarkDetailModel>): Observable<void> {
    context.setState(null);
    return context.dispatch(new CurrentMarkParametersActions.Clear());
  }

  public static getCheckList(): (mark: MarkDetailModel) => CheckListModel {
    return createSelector([CurrentMarkState], (mark: MarkDetailModel) => mark.checkList);
  }

  public static getTemplateTasks(): (mark: MarkDetailModel) => TemplateTask[] {
    return createSelector([CurrentMarkState], (mark: MarkDetailModel) => mark.templateTasks);
  }

  public static getTemplateTasksOrder(): (mark: MarkDetailModel) => string[] {
    return createSelector([CurrentMarkState], (mark: MarkDetailModel) => mark.templateTasksOrder);
  }
}
