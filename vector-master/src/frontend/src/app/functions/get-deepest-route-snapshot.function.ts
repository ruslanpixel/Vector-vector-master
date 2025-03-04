import { ActivatedRouteSnapshot } from '@angular/router';

import { isNullOrUndefined } from './is-null-or-undefined.function';

export function getDeepestRouteSnapshot(route: ActivatedRouteSnapshot): ActivatedRouteSnapshot {
  if (isNullOrUndefined(route)) {
    return route;
  }
  if (!isNullOrUndefined(route.firstChild)) {
    return getDeepestRouteSnapshot(route.firstChild);
  }
  return route;
}
