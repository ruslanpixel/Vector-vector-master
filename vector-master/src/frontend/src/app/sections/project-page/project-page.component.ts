import { ChangeDetectionStrategy, Component, OnDestroy, ViewEncapsulation } from '@angular/core';
import { Router } from '@angular/router';
import { NavLink, PermissionName, PermissionType, ProjectModel } from '@app/declarations';
import { getPermissionString } from '@app/functions';
import { CurrentProjectActions, CurrentProjectState, CurrentStageActions, CurrentUserState } from '@app/stores';
import { Store } from '@ngxs/store';
import { forkJoin, from, Observable, of } from 'rxjs';
import { filter, map, switchMap, take } from 'rxjs/operators';

@Component({
  selector: 'app-project-page',
  templateUrl: './project-page.component.html',
  styleUrls: ['./project-page.component.scss'],
  encapsulation: ViewEncapsulation.Emulated,
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class ProjectPageComponent implements OnDestroy {
  public links: NavLink[] = [
    {
      path: 'stages',
      label: 'Этапы',
      icon: 'view_agenda',
      permissions: [getPermissionString(PermissionName.Stages, PermissionType.Read)]
    },
    {
      path: 'documents',
      label: 'Документы',
      icon: 'attach_file',
      permissions: [getPermissionString(PermissionName.ProjectDocuments, PermissionType.Read)]
    },
    {
      path: 'analytics',
      label: 'Аналитика',
      icon: 'timeline',
      permissions: [getPermissionString(PermissionName.ProjectAnalytics, PermissionType.Read)]
    }
  ];

  private readonly defaultChildPath$: Observable<string> = from(this.links).pipe(
    switchMap((navLink: NavLink) =>
      forkJoin([this.store.selectOnce(CurrentUserState.hasTargetPermission(...navLink.permissions)), of(navLink.path)])
    ),
    filter(([isAvailalbe]: [boolean, string]) => isAvailalbe),
    take(1),
    map(([_, url]: [boolean, string]) => url)
  );

  constructor(private readonly store: Store, private readonly router: Router) {
    this.redirectIfUrlIsRoot();
  }

  public ngOnDestroy(): void {
    this.store.dispatch(new CurrentProjectActions.Clear());
    this.store.dispatch(new CurrentStageActions.Clear());
  }

  private redirectIfUrlIsRoot(): void {
    this.store
      .selectOnce(CurrentProjectState)
      .pipe(
        filter((project: ProjectModel) => this.router.url === `/projects/${project?.id}`),
        switchMap((project: ProjectModel) => forkJoin([of(project), this.defaultChildPath$.pipe(take(1))]))
      )
      .subscribe(([project, path]: [ProjectModel, string]) =>
        this.router.navigate([`/projects/${project.id}/${path}`], { replaceUrl: true })
      );
  }
}
