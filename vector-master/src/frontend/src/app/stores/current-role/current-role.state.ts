import { Injectable } from '@angular/core';
import { VOID } from '@app/constants';
import { DefaultPage, RoleModel } from '@app/declarations';
import { createFakeId, isFakeId, mapToVoid } from '@app/functions';
import { Action, State, StateContext, Store } from '@ngxs/store';
import { Observable, of } from 'rxjs';
import { tap } from 'rxjs/operators';

import { RolesActions } from '../roles/roles.actions';
import { RolesState } from '../roles/roles.state';
import { CurrentRoleActions } from './current-role.actions';

@State<RoleModel>({
  name: 'CurrentRole',
  defaults: null
})
@Injectable()
export class CurrentRoleState {
  constructor(private readonly store: Store) {}

  @Action(CurrentRoleActions.Set)
  public set(context: StateContext<RoleModel>, actionPayload: CurrentRoleActions.Set): Observable<void> {
    return this.store.selectOnce(RolesState.getById(actionPayload.roleId)).pipe(
      tap((role: RoleModel) => {
        context.setState(role);
      }),
      mapToVoid()
    );
  }

  @Action(CurrentRoleActions.SetNew)
  public setNew(context: StateContext<RoleModel>): Observable<void> {
    const newRole: RoleModel = {
      id: createFakeId(),
      name: 'Новая роль',
      defaultPage: DefaultPage.LaborAccounting,
      permissions: [],
      isPredefined: false
    };
    context.setState(newRole);
    return of(VOID);
  }

  @Action(CurrentRoleActions.Save)
  public save(context: StateContext<RoleModel>, actionPayload: CurrentRoleActions.Save): Observable<void> {
    const role: RoleModel = context.getState();
    const updatedRole: RoleModel = {
      ...role,
      ...actionPayload.role
    };
    if (isFakeId(updatedRole.id)) {
      return context.dispatch(new RolesActions.Create(updatedRole));
    }
    return context.dispatch(new RolesActions.Update(updatedRole));
  }

  @Action(CurrentRoleActions.Clear)
  public clear(context: StateContext<RoleModel>): Observable<void> {
    context.setState(null);
    return of(VOID);
  }
}
