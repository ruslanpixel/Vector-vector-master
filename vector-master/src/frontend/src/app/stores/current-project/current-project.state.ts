import { Injectable } from '@angular/core';
import { VOID } from '@app/constants';
import { ProjectModel } from '@app/declarations';
import { mapToVoid } from '@app/functions';
import { ProjectsRequestsService } from '@app/services/requests/projects-requests.service';
import { Action, State, StateContext } from '@ngxs/store';
import { Observable, of } from 'rxjs';
import { tap } from 'rxjs/operators';

import { CurrentProjectActions } from './current-project.actions';

@State<ProjectModel>({
  name: 'CurrentProject',
  defaults: null
})
@Injectable()
export class CurrentProjectState {
  constructor(private readonly projectsRequestsService: ProjectsRequestsService) {}

  @Action(CurrentProjectActions.Get)
  public get(context: StateContext<ProjectModel>, actionPayload: CurrentProjectActions.Get): Observable<void> {
    return this.projectsRequestsService.get(actionPayload.projectId).pipe(
      tap((project: ProjectModel) => context.setState(project)),
      mapToVoid()
    );
  }

  @Action(CurrentProjectActions.Clear)
  public claar(context: StateContext<ProjectModel>): Observable<void> {
    context.setState(null);
    return of(VOID);
  }
}
