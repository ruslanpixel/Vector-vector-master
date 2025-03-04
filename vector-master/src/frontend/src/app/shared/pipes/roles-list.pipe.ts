import { Pipe, PipeTransform } from '@angular/core';
import { RoleModel } from '@app/declarations';
import { getFormattedTranslationKey, isNullOrUndefined } from '@app/functions';
import { TranslatePipe } from '@ngx-translate/core';

@Pipe({
  name: 'rolesList'
})
export class RolesListPipe implements PipeTransform {
  constructor(private readonly translatePipe: TranslatePipe) {}

  public transform(value: RoleModel[]): string {
    return !isNullOrUndefined(value)
      ? value
          .map((role: RoleModel) => this.translatePipe.transform(getFormattedTranslationKey(`USER_ROLE.${role.name}`)))
          .join(', ')
      : '';
  }
}
