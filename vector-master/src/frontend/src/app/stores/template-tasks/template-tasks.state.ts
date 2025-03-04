import { Injectable } from '@angular/core';
import { MarkDetailModel, TemplateTask } from '@app/declarations';
import { mapToVoid } from '@app/functions/rxjs-operators';
import { MarksRequestsService } from '@app/services';
import { Action, State, StateContext } from '@ngxs/store';
import { Observable } from 'rxjs';
import { map, tap } from 'rxjs/operators';

import { TemplateTasksActions } from './template-tasks.actions';

@State<TemplateTask[]>({
  name: 'TemplateTasks',
  defaults: null
})
@Injectable()
export class TemplateTasksState {
  constructor(private readonly marksRequestsService: MarksRequestsService) {}
  @Action(TemplateTasksActions.SetInitialState)
  public setInitialState(
    context: StateContext<TemplateTask[]>,
    actionPayload: TemplateTasksActions.SetInitialState
  ): Observable<void> {
    return this.marksRequestsService.get(actionPayload.markId).pipe(
      map((mark: MarkDetailModel) => mark.templateTasks),
      tap((templateTasks: TemplateTask[]) => context.setState(templateTasks)),
      mapToVoid()
    );
  }
}
