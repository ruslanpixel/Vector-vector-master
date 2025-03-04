import { Pipe, PipeTransform } from '@angular/core';
import { AuthUserModel, CurrentUserModel, UserShortModel } from '@app/declarations';
import { getUserTextRepresentation } from '@app/functions';

@Pipe({
  name: 'userTextRepresentation'
})
export class UserTextRepresentationPipe implements PipeTransform {
  public transform(value: AuthUserModel | CurrentUserModel | UserShortModel): string {
    return getUserTextRepresentation(value);
  }
}
