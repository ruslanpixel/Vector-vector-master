import { ChangeDetectionStrategy, Component } from '@angular/core';
import { Router } from '@angular/router';
import { ROLE_ENTRY_ROUTE_CONST } from '@app/constants';
import {
  AppLink,
  CurrentUserModel,
  CurrentUserRoleModel,
  DefaultPage,
  LayoutAdditionalButton,
  PermissionGroupName,
  PermissionName,
  PermissionType,
  RoleEntryRoute
} from '@app/declarations';
import { StageMarkCreationWizardComponent } from '@app/drawers/stage-mark-creation-wizard';
import { DrawersService } from '@app/features/drawer/services/drawers.service';
import { filterNotNil, getPermissionString, isNullOrUndefined } from '@app/functions';
import { CurrentUserState, MasterStageMarkActions } from '@app/stores';
import { AuthService } from '@meistersoft/auth-client';
import { Store } from '@ngxs/store';
import { forkJoin, from, Observable, of } from 'rxjs';
import { filter, map, switchMap, take } from 'rxjs/operators';

@Component({
  selector: 'app-sections',
  templateUrl: './sections.component.html',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class SectionsComponent {
  public readonly appLinks: AppLink[] = [
    {
      title: 'Планирование',
      url: '/planning',
      defaultPageRelation: DefaultPage.Planning,
      requiredPermissionGroupName: PermissionGroupName.Planning
    },
    {
      title: 'Учет трудозатрат',
      url: '/timesheet',
      defaultPageRelation: DefaultPage.LaborAccounting,
      requiredPermissionGroupName: PermissionGroupName.LaborAccounting
    },
    {
      title: 'Управление проектами',
      url: '/projects',
      defaultPageRelation: DefaultPage.Projects,
      requiredPermissionGroupName: PermissionGroupName.Projects
    },
    {
      title: 'Панель администрирования',
      url: '/admin-panel',
      defaultPageRelation: DefaultPage.AdminPanel,
      requiredPermissionGroupName: PermissionGroupName.AdminPanel
    },
    {
      title: 'План работ',
      url: '/work-plan',
      defaultPageRelation: DefaultPage.WorkPlan,
      requiredPermissionGroupName: PermissionGroupName.WorkPlan
    },
    {
      title: 'Справочники',
      url: '/directories',
      defaultPageRelation: DefaultPage.Directories,
      requiredPermissionGroupName: PermissionGroupName.Directories
    },
    {
      title: 'Аналитика',
      url: '/analytics',
      defaultPageRelation: DefaultPage.Analytics,
      requiredPermissionGroupName: PermissionGroupName.Analytics
    }
  ];

  public readonly additionslButtons: LayoutAdditionalButton[] = [
    {
      icon: 'add-circle',
      content: 'Создать задачу',
      permissions: [getPermissionString(PermissionName.StageMarks, PermissionType.Edit)],
      clickHandler: (): void => this.openAddStageMarksManyDialog()
    }
  ];

  public currentUser$: Observable<CurrentUserModel> = this.store.select(CurrentUserState).pipe(filterNotNil());

  private readonly defaultPageUrl$: Observable<string> = this.currentUser$.pipe(
    switchMap((currentUser: CurrentUserModel) => this.getDefaultPageUrl(currentUser)),
    switchMap((url: string) => {
      if (!isNullOrUndefined(url)) {
        return of(url);
      }
      return this.getFirstAvailableUrl();
    })
  );

  constructor(
    private readonly router: Router,
    private readonly authService: AuthService,
    private readonly drawersService: DrawersService,
    private readonly store: Store
  ) {
    this.redirectIfUrlIsRoot();
  }

  public logout(): void {
    this.authService.logout();
  }

  public openAddStageMarksManyDialog(): void {
    this.store.dispatch(new MasterStageMarkActions.SetInitialState());
    this.drawersService.open(StageMarkCreationWizardComponent, {
      float: 'right',
      hasBackdrop: true,
      closeOnBackdropClick: true,
      data: null
    });
  }

  private redirectIfUrlIsRoot(): void {
    if (this.router.url !== '/') {
      return;
    }
    this.defaultPageUrl$.pipe(take(1)).subscribe((url: string) => this.router.navigate([url]));
  }

  private getDefaultPageUrl(currentUser: CurrentUserModel): Observable<string> {
    const systemRoleDefaultRoute: string = this.getUserDefaultRoute(currentUser.roles);

    if (!isNullOrUndefined(systemRoleDefaultRoute)) {
      return of(systemRoleDefaultRoute);
    }

    const roleWithDefaultPage: CurrentUserRoleModel = currentUser.roles.find(
      (role: CurrentUserRoleModel) => !isNullOrUndefined(role.defaultPage)
    );
    if (isNullOrUndefined(roleWithDefaultPage)) {
      return of(null);
    }

    const dafaultPage: DefaultPage = roleWithDefaultPage.defaultPage;
    const targetAppLink: AppLink = this.appLinks.find(
      (appLink: AppLink) => appLink.defaultPageRelation === dafaultPage
    );
    if (isNullOrUndefined(targetAppLink)) {
      return of(null);
    }

    return this.store
      .selectOnce(CurrentUserState.isPermissionGroupAvailable(targetAppLink.requiredPermissionGroupName))
      .pipe(map((isAvailable: boolean) => (isAvailable ? targetAppLink.url : null)));
  }

  private getUserDefaultRoute(roles: CurrentUserRoleModel[]): string {
    const entryRoutes: RoleEntryRoute[] = roles.reduce((result: RoleEntryRoute[], role: CurrentUserRoleModel) => {
      const entyRoute: RoleEntryRoute = ROLE_ENTRY_ROUTE_CONST.get(role.name);
      if (!isNullOrUndefined(entyRoute)) {
        result.push(entyRoute);
      }
      return result;
    }, []);

    if (Object.is(entryRoutes.length, 0)) {
      return null;
    }

    const roleEntryRoute: RoleEntryRoute = entryRoutes.reduce((previous, current) =>
      previous.priority > current.priority ? previous : current
    );
    return roleEntryRoute.route;
  }

  private getFirstAvailableUrl(): Observable<string> {
    return from(this.appLinks).pipe(
      switchMap((appLink: AppLink) =>
        forkJoin([
          this.store
            .selectOnce(CurrentUserState.isPermissionGroupAvailable(appLink.requiredPermissionGroupName))
            .pipe(take(1)),
          of(appLink.url)
        ])
      ),
      filter(([isAvailable]: [boolean, string]) => isAvailable),
      take(1),
      map(([_, url]: [boolean, string]) => url)
    );
  }
}
