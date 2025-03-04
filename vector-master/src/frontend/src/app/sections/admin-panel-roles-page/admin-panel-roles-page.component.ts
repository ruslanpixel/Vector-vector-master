import { ChangeDetectionStrategy, Component, ViewEncapsulation } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { ConfirmModalData, CurrentUserRoleModel, RoleModel } from '@app/declarations';
import { ModalsService } from '@app/features/modal/services/modals.service';
import { filterTruthy, getFormattedTranslationKey, isNullOrUndefined, sortByProperty } from '@app/functions';
import { getDeepestRouteSnapshot } from '@app/functions/get-deepest-route-snapshot.function';
import { ConfirmModalComponent } from '@app/modals';
import { CurrentRoleState, CurrentUserState, RolesActions, RolesState } from '@app/stores';
import { TranslatePipe } from '@ngx-translate/core';
import { Store } from '@ngxs/store';
import { forkJoin, Observable } from 'rxjs';
import { filter, map, switchMap, take } from 'rxjs/operators';

@Component({
  selector: 'app-admin-panel-roles-page',
  templateUrl: './admin-panel-roles-page.component.html',
  styleUrls: ['./admin-panel-roles-page.component.scss'],
  encapsulation: ViewEncapsulation.Emulated,
  changeDetection: ChangeDetectionStrategy.OnPush,
  providers: [TranslatePipe]
})
export class AdminPanelRolesPageComponent {
  private readonly currentRole$: Observable<RoleModel> = this.store.select(CurrentRoleState);

  public readonly roles$: Observable<RoleModel[]> = this.store.select(RolesState).pipe(
    map((roles: RoleModel[]) =>
      roles.map((role: RoleModel) => {
        if (!role.isPredefined) {
          return role;
        }
        return {
          ...role,
          name: this.translatePipe.transform(getFormattedTranslationKey(`USER_ROLE.${role.name}`))
        };
      })
    ),
    map((roles: RoleModel[]) => sortByProperty(roles, ['name']))
  );

  constructor(
    private readonly store: Store,
    private readonly translatePipe: TranslatePipe,
    private readonly router: Router,
    private readonly modalsService: ModalsService,
    private readonly activatedRoute: ActivatedRoute
  ) {
    this.redirectIfRoleNotSelected();
  }

  public canDeleteRole(role: RoleModel): Observable<boolean> {
    return this.store
      .select(CurrentUserState.roles())
      .pipe(
        map((currentUserRoles: CurrentUserRoleModel[]) =>
          currentUserRoles.every(
            (currentUserRole: CurrentUserRoleModel) => currentUserRole.id !== role.id && !role.isPredefined
          )
        )
      );
  }

  public deleteRole(roleId: string): void {
    const confirmResult$: Observable<boolean> = this.modalsService.open<
      ConfirmModalComponent,
      ConfirmModalData,
      boolean
    >(ConfirmModalComponent, {
      hasBackdrop: true,
      closeOnBackdropClick: true,
      data: {
        message: 'Удалить роль?',
        confirmButtonText: 'Удалить',
        confirmButtonColor: 'negative',
        cancelButtonText: 'Отмена'
      }
    });

    confirmResult$
      .pipe(
        filterTruthy(),
        switchMap(() => forkJoin([this.currentRole$.pipe(take(1)), this.roles$.pipe(take(1))]))
      )

      .subscribe(([currentRole, roles]: [RoleModel, RoleModel[]]) => {
        this.store.dispatch(new RolesActions.Delete(roleId));

        if (currentRole.id === roleId) {
          this.navigateToFirstRole(roles);
        }
      });
  }

  private redirectIfRoleNotSelected(): void {
    this.roles$
      .pipe(
        take(1),
        filter(() => isNullOrUndefined(getDeepestRouteSnapshot(this.activatedRoute.snapshot).params.roleId))
      )
      .subscribe((roles: RoleModel[]) => this.navigateToFirstRole(roles));
  }

  private navigateToFirstRole(roles: RoleModel[]): void {
    if (isNullOrUndefined(roles[0])) {
      this.router.navigateByUrl('/admin-panel/roles/new');
    }
    this.router.navigateByUrl(`/admin-panel/roles/${roles[0].id}`);
  }
}
