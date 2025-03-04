import { Injectable } from '@angular/core';
import { PERMISSION_GROUPS, VOID } from '@app/constants';
import {
  CurrentUserModel,
  CurrentUserRoleModel,
  PermissionAccess,
  PermissionGroup,
  PermissionGroupName,
  PermissionModel,
  PermissionName,
  UserRole
} from '@app/declarations';
import { isNullOrUndefined, mapToVoid, parsePermissionAccessFromString } from '@app/functions';
import { AuthRequestsService } from '@app/services/requests/auth-requests.service';
import { environment } from '@environment';
import { Action, createSelector, State, StateContext } from '@ngxs/store';
import { Observable, of } from 'rxjs';
import { tap } from 'rxjs/operators';

import { CurrentUserActions } from './current-user-actions';

@State<CurrentUserModel>({
  name: 'CurrentUser',
  defaults: null
})
@Injectable()
export class CurrentUserState {
  constructor(private readonly authRequestsService: AuthRequestsService) {}

  @Action(CurrentUserActions.Get)
  public get(context: StateContext<CurrentUserModel>): Observable<void> {
    return this.authRequestsService.getCurrentUser().pipe(
      tap((currentUser: CurrentUserModel) => context.setState(currentUser)),
      mapToVoid()
    );
  }

  @Action(CurrentUserActions.AttachRole)
  public attachRole(
    context: StateContext<CurrentUserModel>,
    actionPayload: CurrentUserActions.AttachRole
  ): Observable<void> {
    const currentUser: CurrentUserModel = context.getState();
    if (currentUser.id !== actionPayload.userId) {
      return of(VOID);
    }

    const updatedCurrentUser: CurrentUserModel = {
      ...currentUser,
      roles: [...currentUser.roles, actionPayload.role]
    };
    context.setState(updatedCurrentUser);

    return of(VOID);
  }

  public static userId(): (currentUser: CurrentUserModel) => string {
    return createSelector([CurrentUserState], (currentUser: CurrentUserModel) => currentUser.id);
  }

  public static roles(): (currentUser: CurrentUserModel) => CurrentUserRoleModel[] {
    return createSelector([CurrentUserState], (currentUser: CurrentUserModel) => currentUser.roles);
  }

  public static hasTargetRole(...roles: UserRole[]): (currentUserRoles: CurrentUserRoleModel[]) => boolean {
    return createSelector([CurrentUserState.roles()], (currentUserRoles: CurrentUserRoleModel[]) =>
      roles.some((role: UserRole) =>
        currentUserRoles.some((currentUserRole: CurrentUserRoleModel) => currentUserRole.name === role)
      )
    );
  }

  public static permissions(): (currentUser: CurrentUserModel) => PermissionModel[] {
    return createSelector([CurrentUserState], (currentUser: CurrentUserModel) => {
      return currentUser.roles.reduce((result: PermissionModel[], role: CurrentUserRoleModel) => {
        for (const permission of role.permissions) {
          const isDuplicate: boolean = result.some(
            (resultPermission: PermissionModel) => resultPermission.id === permission.id
          );
          if (isDuplicate) {
            continue;
          }

          result.push(permission);
        }

        return result;
      }, []);
    });
  }

  public static hasTargetPermission(...permissionList: string[]): (permissions: PermissionModel[]) => boolean;
  public static hasTargetPermission(
    ...permissionAccessList: PermissionAccess[]
  ): (permissions: PermissionModel[]) => boolean;

  public static hasTargetPermission(
    ...permissionAccessList: PermissionAccess[] | string[]
  ): (permissions: PermissionModel[]) => boolean {
    return createSelector([CurrentUserState.permissions()], (permissions: PermissionModel[]) => {
      return permissionAccessList.some((permissionAccess: PermissionAccess | string) => {
        const parsedPermissionAccess: PermissionAccess =
          typeof permissionAccess === 'string' ? parsePermissionAccessFromString(permissionAccess) : permissionAccess;

        if (isNullOrUndefined(parsedPermissionAccess) && !environment.production) {
          console.warn(`Wrong permission access string '${permissionAccess}'`);
        }

        return permissions.some(
          (permission: PermissionModel) =>
            permission.name === parsedPermissionAccess.name && permission.type === parsedPermissionAccess.type
        );
      });
    });
  }

  public static isPermissionGroupAvailable(
    permissionGroupName: PermissionGroupName
  ): (permissions: PermissionModel[]) => boolean {
    return createSelector([CurrentUserState.permissions()], (permissions: PermissionModel[]) => {
      if (isNullOrUndefined(permissionGroupName)) {
        return false;
      }

      const targetPermissionGroup: PermissionGroup = PERMISSION_GROUPS.find(
        (permissionGroup: PermissionGroup) => permissionGroup.name === permissionGroupName
      );
      const requiredPermissionNames: PermissionName[] = targetPermissionGroup.permissionNames;

      const hasRequiredPermission: boolean = permissions.some((permission: PermissionModel) =>
        requiredPermissionNames.includes(permission.name)
      );
      return hasRequiredPermission;
    });
  }
}
