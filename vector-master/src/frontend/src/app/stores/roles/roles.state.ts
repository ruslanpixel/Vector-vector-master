import { Injectable } from '@angular/core';
import { Router } from '@angular/router';
import { VOID } from '@app/constants';
import { RoleModel } from '@app/declarations';
import { mapToVoid, tapError } from '@app/functions';
import { AlertService } from '@app/services/alert.service';
import { RolesRequestsService } from '@app/services/requests/roles-requests.service';
import { Action, createSelector, State, StateContext } from '@ngxs/store';
import { Observable } from 'rxjs';
import { map, tap } from 'rxjs/operators';

import { RolesActions } from './roles.actions';

@State<RoleModel[]>({
  name: 'Roles',
  defaults: null
})
@Injectable()
export class RolesState {
  constructor(
    private readonly rolesRequestsService: RolesRequestsService,
    private readonly alertService: AlertService,
    private readonly router: Router
  ) {}

  @Action(RolesActions.GetAll)
  public getAll(context: StateContext<RoleModel[]>): Observable<void> {
    return this.rolesRequestsService.getAll().pipe(
      map((roles: RoleModel[]) => {
        context.setState(roles);
        return VOID;
      })
    );
  }

  @Action(RolesActions.Create)
  public create(context: StateContext<RoleModel[]>, actionPayload: RolesActions.Create): Observable<void> {
    const roles: RoleModel[] = context.getState();
    const updatedRoles: RoleModel[] = [...roles, actionPayload.role];
    context.setState(updatedRoles);

    return this.rolesRequestsService.post(actionPayload.role).pipe(
      tap((serverRole: RoleModel) => {
        const updatedRoelsWithoutFakeId: RoleModel[] = updatedRoles.map((role: RoleModel) => {
          if (role.id !== actionPayload.role.id) {
            return role;
          }
          return serverRole;
        });
        context.setState(updatedRoelsWithoutFakeId);
        this.router.navigate([`/admin-panel/roles/${serverRole.id}`]);
      }),
      tapError(() => {
        context.setState(roles);
        this.alertService.error('Не удалось создать роль');
      }),
      mapToVoid()
    );
  }

  @Action(RolesActions.Update)
  public update(context: StateContext<RoleModel[]>, actionPayload: RolesActions.Update): Observable<void> {
    const roles: RoleModel[] = context.getState();
    const updatedRoles: RoleModel[] = roles.map((role: RoleModel) => {
      if (role.id !== actionPayload.role.id) {
        return role;
      }
      return actionPayload.role;
    });

    context.setState(updatedRoles);

    return this.rolesRequestsService.put(actionPayload.role).pipe(
      tapError(() => {
        context.setState(roles);
        this.alertService.error('Не удалось изменить роль');
      }),
      mapToVoid()
    );
  }

  @Action(RolesActions.Delete)
  public delete(context: StateContext<RoleModel[]>, actionPayload: RolesActions.Delete): Observable<void> {
    const roles: RoleModel[] = context.getState();
    const updatedRoles: RoleModel[] = roles.filter((role: RoleModel) => role.id !== actionPayload.roleId);
    context.setState(updatedRoles);

    return this.rolesRequestsService.delete(actionPayload.roleId).pipe(
      tapError(() => {
        context.setState(roles);
        this.alertService.error('Не удалось удалить роль');
      }),
      mapToVoid()
    );
  }

  public static getById(roleId: string): (roles: RoleModel[]) => RoleModel {
    return createSelector([RolesState], (roles: RoleModel[]) => roles.find((role: RoleModel) => role.id === roleId));
  }
}
