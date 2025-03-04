import { Injectable } from '@angular/core';
import { ActivatedRouteSnapshot, CanActivate } from '@angular/router';
import { LayoutErrorsService } from '@app/services';
import { CurrentUserState } from '@app/stores';
import { Store } from '@ngxs/store';
import { Observable } from 'rxjs';
import { map } from 'rxjs/operators';

@Injectable({
  providedIn: 'root'
})
export class PermissionsGuard implements CanActivate {
  constructor(private readonly store: Store, private readonly layoutErrorsService: LayoutErrorsService) {}

  public canActivate(activatedRouteSnapshot: ActivatedRouteSnapshot): Observable<boolean> {
    const requiredPermissions: string[] = activatedRouteSnapshot.data.requiredPermissions;
    return this.store.selectOnce(CurrentUserState.hasTargetPermission(...requiredPermissions)).pipe(
      map((hasTargetPermissions: boolean) => {
        if (!hasTargetPermissions) {
          this.layoutErrorsService.setForbiddenError();
        }
        return true;
      })
    );
  }
}
