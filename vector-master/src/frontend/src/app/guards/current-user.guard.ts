import { Injectable } from '@angular/core';
import { ActivatedRouteSnapshot, CanActivate, RouterStateSnapshot } from '@angular/router';
import { CurrentUserStoreResolver } from '@app/declarations/classes/store-resolvers';
import { AuthService } from '@meistersoft/auth-client';
import { Store } from '@ngxs/store';
import { Observable, of } from 'rxjs';
import { map, take } from 'rxjs/operators';

@Injectable({
  providedIn: 'root'
})
export class CurrentUserGuard implements CanActivate {
  constructor(private readonly store: Store, private readonly authService: AuthService) {}

  public canActivate(
    activatedRouteSnapshot: ActivatedRouteSnapshot,
    routerStateSnapshot: RouterStateSnapshot
  ): Observable<boolean> {
    if (!this.authService.isAuthorized) {
      return of(false);
    }

    return new CurrentUserStoreResolver(this.store, this.authService)
      .resolve({
        activatedRoute: activatedRouteSnapshot,
        routerState: routerStateSnapshot
      })
      .pipe(
        take(1),
        map(() => true)
      );
  }
}
