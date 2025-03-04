import { Component } from '@angular/core';
import { Router } from '@angular/router';
import { NavLink, PermissionName, PermissionType } from '@app/declarations';
import { getPermissionString } from '@app/functions';
import { CurrentUserState } from '@app/stores';
import { Store } from '@ngxs/store';
import { forkJoin, from, Observable, of } from 'rxjs';
import { filter, map, switchMap, take } from 'rxjs/operators';

@Component({
  selector: 'app-directories-page',
  templateUrl: './directories-page.component.html',
  styleUrls: ['./directories-page.component.scss']
})
export class DirectoriesPageComponent {
  public links: NavLink[] = [
    {
      path: 'marks',
      label: 'Состав документации',
      icon: 'all_inbox',
      permissions: [getPermissionString(PermissionName.Marks, PermissionType.Read)]
    },
    {
      path: 'contacts',
      label: 'Контрагенты',
      icon: 'contact_phone',
      permissions: [getPermissionString(PermissionName.Counterparties, PermissionType.Read)]
    }
  ];

  private readonly defaultChildPath$: Observable<string> = from(this.links).pipe(
    switchMap((navLink: NavLink) =>
      forkJoin([
        this.store.selectOnce(CurrentUserState.hasTargetPermission(...navLink.permissions)).pipe(take(1)),
        of(navLink.path)
      ])
    ),
    filter(([isAvailalbe]: [boolean, string]) => isAvailalbe),
    take(1),
    map(([_, url]: [boolean, string]) => url)
  );

  constructor(private readonly store: Store, private readonly router: Router) {
    this.redirectIfUrlIsRoot();
  }

  private redirectIfUrlIsRoot(): void {
    if (this.router.url !== '/directories') {
      return;
    }
    this.defaultChildPath$.pipe(take(1)).subscribe((path: string) => this.router.navigate([`/directories/${path}`]));
  }
}
