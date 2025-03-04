import { Injectable } from '@angular/core';
import { SafeUrl } from '@angular/platform-browser';
import { VOID } from '@app/constants';
import { CounterPartModel } from '@app/declarations';
import { mapToVoid, tapError } from '@app/functions/rxjs-operators';
import { AlertService, CounterPartiesRequestsService } from '@app/services';
import { Action, createSelector, State, StateContext } from '@ngxs/store';
import { Observable, of } from 'rxjs';
import { switchMap, tap } from 'rxjs/operators';

import { CounterpartiesActions } from './counterparties.actions';

@State<CounterPartModel[]>({
  name: 'Counterparties',
  defaults: null
})
@Injectable()
export class CounterpartiesState {
  constructor(
    private readonly counterPartiesRequestsService: CounterPartiesRequestsService,
    private readonly alertService: AlertService
  ) {}
  @Action(CounterpartiesActions.GetAll)
  public getAll(context: StateContext<CounterPartModel[]>): Observable<void> {
    return this.counterPartiesRequestsService.getAll().pipe(
      tap((counterparties: CounterPartModel[]) => context.setState(counterparties)),
      mapToVoid()
    );
  }

  @Action(CounterpartiesActions.GetImage)
  public getImage(
    context: StateContext<CounterPartModel[]>,
    actionPayload: CounterpartiesActions.GetImage
  ): Observable<void> {
    return this.counterPartiesRequestsService.getImage(actionPayload.counterparityId).pipe(
      tap((imageUrl: SafeUrl) =>
        context.dispatch(new CounterpartiesActions.UpdateImageInStore(actionPayload.counterparityId, imageUrl))
      ),
      mapToVoid()
    );
  }

  @Action(CounterpartiesActions.UpdateImageInStore)
  public updateImageInStore(
    context: StateContext<CounterPartModel[]>,
    actionPayload: CounterpartiesActions.UpdateImageInStore
  ): Observable<void> {
    const currentState: CounterPartModel[] = context.getState();

    const updatedState: CounterPartModel[] = currentState.map((counterparty: CounterPartModel) => {
      if (counterparty.id === actionPayload.counterparityId) {
        counterparty = { ...counterparty, imageUrl: actionPayload.imageUrl, hasImage: true };
      }
      return counterparty;
    });

    context.setState(updatedState);

    return of(VOID);
  }

  @Action(CounterpartiesActions.PutImage)
  public putImage(
    context: StateContext<CounterPartModel[]>,
    actionPayload: CounterpartiesActions.PutImage
  ): Observable<void> {
    const currentState: CounterPartModel[] = context.getState();

    return this.counterPartiesRequestsService.putImage(actionPayload.counterparityId, actionPayload.file).pipe(
      tapError(() => {
        context.setState(currentState);
        this.alertService.error('Не удалось загрузить изображение');
      }),
      switchMap(() => this.counterPartiesRequestsService.getImage(actionPayload.counterparityId)),
      tap((imageUrl: SafeUrl) =>
        context.dispatch(new CounterpartiesActions.UpdateImageInStore(actionPayload.counterparityId, imageUrl))
      ),
      mapToVoid()
    );
  }

  @Action(CounterpartiesActions.DeleteImage)
  public deleteImage(
    context: StateContext<CounterPartModel[]>,
    actionPayload: CounterpartiesActions.DeleteImage
  ): Observable<void> {
    const currentState: CounterPartModel[] = context.getState();
    const modifiedState: CounterPartModel[] = currentState.map((counterparty: CounterPartModel) => {
      if (counterparty.id === actionPayload.counterparityId) {
        const modifiedCounterparty: CounterPartModel = { ...counterparty, hasImage: false, imageUrl: null };
        return modifiedCounterparty;
      }
      return counterparty;
    });

    context.setState(modifiedState);

    return this.counterPartiesRequestsService.deleteImage(actionPayload.counterparityId).pipe(
      tapError(() => {
        context.setState(currentState);
        this.alertService.error('Не удалось удалить изображение');
      })
    );
  }

  public static getById(counterparityId: string): (counterparities: CounterPartModel[]) => CounterPartModel {
    return createSelector([CounterpartiesState], (counterparities: CounterPartModel[]) =>
      counterparities.find((counterparity: CounterPartModel) => counterparity.id === counterparityId)
    );
  }
}
