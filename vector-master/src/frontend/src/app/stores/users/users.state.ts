import { Injectable } from '@angular/core';
import { VOID } from '@app/constants';
import { PermissionAccess, PermissionModel, RoleModel } from '@app/declarations';
import { UserShortModel } from '@app/declarations/models/user-short.model';
import { isNullOrUndefined, tapError } from '@app/functions';
import { AlertService } from '@app/services/alert.service';
import { RolesRequestsService } from '@app/services/requests/roles-requests.service';
import { UsersRequestsService } from '@app/services/requests/users-requests.service';
import { Action, createSelector, State, StateContext } from '@ngxs/store';
import { Observable, of } from 'rxjs';
import { map, switchMap } from 'rxjs/operators';

import { CurrentUserActions } from '../current-user/current-user-actions';
import { RolesState } from '../roles/roles.state';
import { UsersActions } from './users.actions';

@State<UserShortModel[]>({
  name: 'Users',
  defaults: null
})
@Injectable()
export class UsersState {
  constructor(
    private readonly usersRequestsService: UsersRequestsService,
    private readonly rolesRequestsService: RolesRequestsService,
    private readonly alertService: AlertService
  ) {}

  @Action(UsersActions.GetAll)
  public getAll(context: StateContext<UserShortModel[]>): Observable<void> {
    return this.usersRequestsService.getAllShort().pipe(
      map((users: UserShortModel[]) => {
        context.setState(users);
        return VOID;
      })
    );
  }

  @Action(UsersActions.AttachRole)
  public attachRole(context: StateContext<UserShortModel[]>, actionPayload: UsersActions.AttachRole): Observable<void> {
    const users: UserShortModel[] = context.getState();
    const updatedUsers: UserShortModel[] = users.map((user: UserShortModel) => {
      if (
        user.id === actionPayload.userId &&
        isNullOrUndefined(user.roles.find(role => role.id === actionPayload.role.id))
      ) {
        return {
          ...user,
          roles: [...user.roles, actionPayload.role]
        };
      }
      return user;
    });
    context.setState(updatedUsers);

    if (!actionPayload.withRequest) {
      return of(VOID);
    }

    return this.rolesRequestsService.postAssignUser(actionPayload.role.id, actionPayload.userId).pipe(
      tapError(() => {
        context.dispatch(new UsersActions.DetachRole(actionPayload.userId, actionPayload.role, false));
        this.alertService.error('Не удалось добавить роль пользователю');
      }),
      switchMap(() => context.dispatch(new CurrentUserActions.AttachRole(actionPayload.userId, actionPayload.role)))
    );
  }

  @Action(UsersActions.DetachRole)
  public detachRole(context: StateContext<UserShortModel[]>, actionPayload: UsersActions.AttachRole): Observable<void> {
    const users: UserShortModel[] = context.getState();
    const updatedUsers: UserShortModel[] = users.map((user: UserShortModel) => {
      if (
        user.id === actionPayload.userId &&
        !isNullOrUndefined(user.roles.find(role => role.id === actionPayload.role.id))
      ) {
        return {
          ...user,
          roles: user.roles.filter(role => role.id !== actionPayload.role.id)
        };
      }
      return user;
    });
    context.setState(updatedUsers);

    if (!actionPayload.withRequest) {
      return of(VOID);
    }

    return this.rolesRequestsService.postUnassignUser(actionPayload.role.id, actionPayload.userId).pipe(
      tapError(() => {
        context.dispatch(new UsersActions.AttachRole(actionPayload.userId, actionPayload.role, false));
        this.alertService.error('Не удалось удалить роль пользователю');
      })
    );
  }

  public static getById(userId: string): (users: UserShortModel[]) => UserShortModel {
    return createSelector([UsersState], (users: UserShortModel[]) =>
      users.find((user: UserShortModel) => user.id === userId)
    );
  }

  public static getByRoles(roleNames: string[]): (users: UserShortModel[]) => UserShortModel[] {
    return createSelector([UsersState], (users: UserShortModel[]) =>
      users.filter((user: UserShortModel) => {
        const userRoleNames: string[] = user.roles.map((role: RoleModel) => role.name);
        return roleNames.every((roleName: string) => userRoleNames.includes(roleName));
      })
    );
  }

  public static getByPermissions(
    permissionAccessList: PermissionAccess[]
  ): (roles: RoleModel[], users: UserShortModel[]) => UserShortModel[] {
    return createSelector([RolesState, UsersState], (roles: RoleModel[], users: UserShortModel[]) =>
      users.filter((user: UserShortModel) => {
        const userRoles: RoleModel[] = user.roles;
        const userPermissions: PermissionModel[] = userRoles.reduce(
          (permissions: PermissionModel[], role: RoleModel) => {
            const targetRole: RoleModel = roles.find((storeRole: RoleModel) => storeRole.id === role.id);
            permissions.push(...targetRole.permissions);
            return permissions;
          },
          []
        );

        return permissionAccessList.every((permissionAccess: PermissionAccess) =>
          userPermissions.some(
            (permission: PermissionModel) =>
              permission.name === permissionAccess.name && permission.type === permissionAccess.type
          )
        );
      })
    );
  }
}
