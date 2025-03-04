import { Injectable } from '@angular/core';
import { VOID } from '@app/constants';
import { MarkParameterType } from '@app/declarations';
import { MarkDetailModel, MarkParameterModel } from '@app/declarations/models';
import { isFakeId, mapToVoid, tapError } from '@app/functions';
import { AlertService, MarkParametersRequestsService, MarksRequestsService } from '@app/services';
import { Action, State, StateContext, Store } from '@ngxs/store';
import { Observable, of } from 'rxjs';
import { tap } from 'rxjs/operators';

import { CurrentMarkState } from '../current-mark/current-mark.state';
import { CurrentMarkParametersActions } from './current-mark-parameters.actions';

@State<MarkParameterModel[]>({
  name: 'CurrentMarkParameters',
  defaults: null
})
@Injectable()
export class CurrentMarkParametersState {
  constructor(
    private readonly store: Store,
    private readonly marksRequestsService: MarksRequestsService,
    private readonly markParametersRequestsService: MarkParametersRequestsService,
    private readonly alertService: AlertService
  ) {}

  @Action(CurrentMarkParametersActions.GetAll)
  public getAll(
    context: StateContext<MarkParameterModel[]>,
    actionPayload: CurrentMarkParametersActions.GetAll
  ): Observable<void> {
    return this.marksRequestsService.getParameters(actionPayload.markId).pipe(
      tap((parameters: MarkParameterModel[]) => context.setState(parameters)),
      mapToVoid()
    );
  }

  @Action(CurrentMarkParametersActions.Add)
  public add(
    context: StateContext<MarkParameterModel[]>,
    actionPayload: CurrentMarkParametersActions.Add
  ): Observable<void> {
    return this.store.selectOnce(CurrentMarkState).pipe(
      tap((mark: MarkDetailModel) => {
        const newParameter: MarkParameterModel = {
          id: actionPayload.fakeId,
          markId: mark.id,
          name: '',
          description: '',
          type: MarkParameterType.Number,
          unit: '',
          variableName: '',
          availableValues: null,
          isEnabled: true
        };
        const parameters: MarkParameterModel[] = context.getState();
        const modifiedParameters: MarkParameterModel[] = [...parameters, newParameter];
        context.setState(modifiedParameters);
      }),
      mapToVoid()
    );
  }

  @Action(CurrentMarkParametersActions.Save)
  public save(
    context: StateContext<MarkParameterModel[]>,
    actionPayload: CurrentMarkParametersActions.Save
  ): Observable<void> {
    const parameters: MarkParameterModel[] = context.getState();
    const modifiedParameters: MarkParameterModel[] = parameters.map((parameter: MarkParameterModel) => {
      if (parameter.id === actionPayload.id) {
        return actionPayload.parameter;
      }
      return parameter;
    });
    context.setState(modifiedParameters);

    const postRequest$: Observable<void> = this.markParametersRequestsService.post(actionPayload.parameter).pipe(
      tap((backendParameter: MarkParameterModel) => {
        const modifiedParametersWithNoneFakeParameter: MarkParameterModel[] = parameters.map(
          (parameter: MarkParameterModel) => {
            if (parameter.id === actionPayload.id) {
              return backendParameter;
            }
            return parameter;
          }
        );
        context.setState(modifiedParametersWithNoneFakeParameter);
      }),
      mapToVoid()
    );

    const putRequest$: Observable<void> = this.markParametersRequestsService.put(
      actionPayload.id,
      actionPayload.parameter,
      actionPayload.resetValues
    );

    const request$: Observable<void> = isFakeId(actionPayload.id) ? postRequest$ : putRequest$;

    return request$.pipe(
      tapError(() => {
        this.alertService.error('Не удалось сохранить параметр');
        context.setState(parameters);
      })
    );
  }

  @Action(CurrentMarkParametersActions.Remove)
  public remove(
    context: StateContext<MarkParameterModel[]>,
    actionPayload: CurrentMarkParametersActions.Remove
  ): Observable<void> {
    const parameters: MarkParameterModel[] = context.getState();
    const modifiedParameters: MarkParameterModel[] = parameters.filter(
      (parameter: MarkParameterModel) => parameter.id !== actionPayload.id
    );
    context.setState(modifiedParameters);

    if (isFakeId(actionPayload.id)) {
      return of(VOID);
    }
    return this.markParametersRequestsService.delete(actionPayload.id).pipe(
      tapError(() => {
        this.alertService.error('Не удалось удалить параметр');
        context.setState(parameters);
      })
    );
  }

  @Action(CurrentMarkParametersActions.SetEnabled)
  public setEnabled(
    context: StateContext<MarkParameterModel[]>,
    actionPayload: CurrentMarkParametersActions.SetEnabled
  ): Observable<void> {
    const parameters: MarkParameterModel[] = context.getState();
    const modifiedParameters: MarkParameterModel[] = parameters.map((parameter: MarkParameterModel) => {
      if (parameter.id === actionPayload.id) {
        return {
          ...parameter,
          isEnabled: actionPayload.isEnabled
        };
      }
      return parameter;
    });

    context.setState(modifiedParameters);
    return this.markParametersRequestsService
      .postEnabled(actionPayload.id, actionPayload.markId, actionPayload.isEnabled)
      .pipe(
        tapError(() => {
          this.alertService.error('Не удалось изменить активность параметра');
          context.setState(parameters);
        })
      );
  }

  @Action(CurrentMarkParametersActions.Clear)
  public clear(context: StateContext<MarkParameterModel[]>): Observable<void> {
    context.setState(null);
    return of(VOID);
  }
}
