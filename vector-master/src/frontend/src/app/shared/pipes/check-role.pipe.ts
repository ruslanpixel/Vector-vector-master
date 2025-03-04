import { Pipe, PipeTransform } from '@angular/core';
import { RoleModel } from '@app/declarations';
import { isNullOrUndefined } from '@app/functions';

@Pipe({
  name: 'checkRole'
})
export class CheckRolePipe implements PipeTransform {
  public transform(userRoles: RoleModel[], role?: RoleModel): boolean {
    if (isNullOrUndefined(userRoles) || isNullOrUndefined(role)) {
      return false;
    }

    return userRoles.map(item => item.id).includes(role.id);
  }
}
