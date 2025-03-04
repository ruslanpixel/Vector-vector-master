import { Injectable } from '@angular/core';
import { PermissionModel } from '@app/declarations';
import { mapToVoid } from '@app/functions';
import { PermissionsRequestsService } from '@app/services';
import { Action, State, StateContext } from '@ngxs/store';
import { Observable } from 'rxjs';
import { map } from 'rxjs/operators';

import { PermissionsActions } from './permissions.actions';

@State<PermissionModel[]>({
  name: 'Permissions',
  defaults: null
})
@Injectable()
export class PermissionsState {
  constructor(private readonly permissionsRequestsService: PermissionsRequestsService) {}

  @Action(PermissionsActions.GetAll)
  public getAll(context: StateContext<PermissionModel[]>): Observable<void> {
    return this.permissionsRequestsService.getAll().pipe(
      map((permissions: PermissionModel[]) => context.setState(permissions)),
      mapToVoid()
    );
  }
}
