import { TeamShortModel } from '@app/declarations';
import { isNullOrUndefined } from '@app/functions/is-null-or-undefined.function';

export function getTeamTextRepresentation(displayObject: TeamShortModel): string {
  return isNullOrUndefined(displayObject) ? '' : displayObject.name;
}
