import { ChangeDetectionStrategy, Component } from '@angular/core';
import { Router } from '@angular/router';
import { NavLink, PermissionName, PermissionType } from '@app/declarations';
import { getPermissionString } from '@app/functions';
import { CurrentUserState } from '@app/stores';
import { Store } from '@ngxs/store';
import { forkJoin, from, Observable, of } from 'rxjs';
import { filter, map, switchMap, take } from 'rxjs/operators';

@Component({
  selector: 'app-admin-panel-page',
  templateUrl: './admin-panel-page.component.html',
  styleUrls: ['./admin-panel-page.component.scss'],
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class AdminPanelPageComponent {
  public links: NavLink[] = [
    {
      path: 'users',
      label: 'Пользователи',
      icon: 'account_circle',
      permissions: [getPermissionString(PermissionName.Users, PermissionType.Read)]
    },
    {
      path: 'roles',
      label: 'Роли',
      icon: 'perm_identity',
      permissions: [getPermissionString(PermissionName.Roles, PermissionType.Read)]
    },
    {
      path: 'teams',
      label: 'Подразделения',
      icon: 'group',
      permissions: [getPermissionString(PermissionName.Teams, PermissionType.Read)]
    },
    {
      path: 'schedule',
      label: 'Производственный календарь',
      icon: 'calendar_today',
      permissions: [getPermissionString(PermissionName.Calendar, PermissionType.Read)]
    },
    {
      path: 'service-tasks',
      label: 'Общие задачи',
      icon: 'assignment',
      permissions: [getPermissionString(PermissionName.ServiceTasks, PermissionType.Read)]
    }
  ];

  private readonly defaultChildPath$: Observable<string> = from(this.links).pipe(
    switchMap((navLink: NavLink) =>
      forkJoin([this.store.selectOnce(CurrentUserState.hasTargetPermission(...navLink.permissions)), of(navLink.path)])
    ),
    filter(([isAvailable]: [boolean, string]) => isAvailable),
    take(1),
    map(([_, url]: [boolean, string]) => url)
  );

  constructor(private readonly store: Store, private readonly router: Router) {
    this.redirectIfUrlIsRoot();
  }

  private redirectIfUrlIsRoot(): void {
    if (this.router.url !== '/admin-panel') {
      return;
    }
    this.defaultChildPath$.pipe(take(1)).subscribe((path: string) => this.router.navigate([`/admin-panel/${path}`]));
  }
}
