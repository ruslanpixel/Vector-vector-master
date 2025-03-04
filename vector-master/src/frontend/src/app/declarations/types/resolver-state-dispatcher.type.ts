import { ActivatedRouteSnapshot, RouterStateSnapshot } from '@angular/router';
import { Store } from '@ngxs/store';
import { Observable } from 'rxjs';

export type ResolverStateDispatcher = (
  store: Store,
  activatedRoute?: ActivatedRouteSnapshot,
  routerState?: RouterStateSnapshot
) => Observable<void>;
