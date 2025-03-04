import { Injectable } from '@angular/core';
import { ServiceTaskModel } from '@app/declarations';
import { mapToVoid, tapError } from '@app/functions';
import { AlertService, ServiceTasksRequestsService } from '@app/services';
import { Action, createSelector, State, StateContext } from '@ngxs/store';
import { Observable } from 'rxjs';
import { tap } from 'rxjs/operators';

import { ServiceTasksActions } from './service-tasks.actions';

@State<ServiceTaskModel[]>({
  name: 'ServiceTasks',
  defaults: null
})
@Injectable()
export class ServiceTasksState {
  constructor(
    private readonly serviceTasksRequestsService: ServiceTasksRequestsService,
    private readonly alertService: AlertService
  ) {}

  @Action(ServiceTasksActions.GetAll)
  public getAll(context: StateContext<ServiceTaskModel[]>): Observable<void> {
    return this.serviceTasksRequestsService.getServiceTasks().pipe(
      tap((serviceTasks: ServiceTaskModel[]) => context.setState(serviceTasks)),
      mapToVoid()
    );
  }

  @Action(ServiceTasksActions.Create)
  public create(
    context: StateContext<ServiceTaskModel[]>,
    actionPayload: ServiceTasksActions.Create
  ): Observable<void> {
    const currentState: ServiceTaskModel[] = context.getState();

    context.setState([...currentState, actionPayload.serviceTask]);

    return this.serviceTasksRequestsService.postServiceTask(actionPayload.serviceTask).pipe(
      tapError(() => {
        context.setState(currentState);
        this.alertService.error('Не удалось создать общую задачу');
      }),
      mapToVoid()
    );
  }

  @Action(ServiceTasksActions.Edit)
  public edit(context: StateContext<ServiceTaskModel[]>, actionPayload: ServiceTasksActions.Edit): Observable<void> {
    const currentState: ServiceTaskModel[] = context.getState();
    const modifiedState: ServiceTaskModel[] = currentState.map((serviceTask: ServiceTaskModel) => {
      if (serviceTask.id === actionPayload.serviceTask.id) {
        return actionPayload.serviceTask;
      }
      return serviceTask;
    });

    context.setState(modifiedState);

    return this.serviceTasksRequestsService.putServiceTask(actionPayload.serviceTask).pipe(
      tapError(() => {
        context.setState(currentState);
        this.alertService.error('Не удалось изменить общую задачу');
      })
    );
  }

  @Action(ServiceTasksActions.Delete)
  public delete(
    context: StateContext<ServiceTaskModel[]>,
    actionPayload: ServiceTasksActions.Delete
  ): Observable<void> {
    const currentState: ServiceTaskModel[] = context.getState();
    const modifiedState: ServiceTaskModel[] = currentState.filter(
      (serviceTask: ServiceTaskModel) => serviceTask.id !== actionPayload.serviceTaskId
    );
    context.setState(modifiedState);

    return this.serviceTasksRequestsService.deleteServiceTask(actionPayload.serviceTaskId).pipe(
      tapError(() => {
        context.setState(currentState);
        this.alertService.error('Не удалось изменить общую задачу');
      })
    );
  }

  public static getById(serviceTaskId: string): (serviceTasks: ServiceTaskModel[]) => ServiceTaskModel {
    return createSelector([ServiceTasksState], (serviceTasks: ServiceTaskModel[]) =>
      serviceTasks.find((serviceTask: ServiceTaskModel) => serviceTask.id === serviceTaskId)
    );
  }
}
