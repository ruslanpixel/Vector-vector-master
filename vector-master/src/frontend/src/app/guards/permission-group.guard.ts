import { Injectable } from '@angular/core';
import { ActivatedRouteSnapshot, CanActivate } from '@angular/router';
import { PermissionGroupName } from '@app/declarations';
import { LayoutErrorsService } from '@app/services';
import { CurrentUserState } from '@app/stores';
import { Store } from '@ngxs/store';
import { Observable } from 'rxjs';
import { map } from 'rxjs/operators';

@Injectable({
  providedIn: 'root'
})
export class PermissionGroupGuard implements CanActivate {
  constructor(private readonly store: Store, private readonly layoutErrorsService: LayoutErrorsService) {}

  public canActivate(activatedRouteSnapshot: ActivatedRouteSnapshot): Observable<boolean> {
    const requiredPermissionGroupName: PermissionGroupName = activatedRouteSnapshot.data.requiredPermissionGroupName;

    return this.store.selectOnce(CurrentUserState.isPermissionGroupAvailable(requiredPermissionGroupName)).pipe(
      map((isPermissionGroupAvailable: boolean) => {
        if (!isPermissionGroupAvailable) {
          this.layoutErrorsService.setForbiddenError();
        }
        return true;
      })
    );
  }
}
