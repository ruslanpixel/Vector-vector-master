import { ActivatedRoute } from '@angular/router';

import { isNullOrUndefined } from './is-null-or-undefined.function';

export function getDeepestRoute(route: ActivatedRoute): ActivatedRoute {
  if (isNullOrUndefined(route)) {
    return route;
  }
  if (!isNullOrUndefined(route.firstChild)) {
    return getDeepestRoute(route.firstChild);
  }
  return route;
}
