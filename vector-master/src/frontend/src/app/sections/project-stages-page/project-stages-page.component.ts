import { ChangeDetectionStrategy, Component, OnDestroy, ViewEncapsulation } from '@angular/core';
import { ActivatedRoute, ActivatedRouteSnapshot, NavigationEnd, Router, RouterEvent } from '@angular/router';
import { PermissionName, PermissionType, PlaneTreeNode } from '@app/declarations';
import { StagesTreeMode } from '@app/declarations/enums/stages-tree-mode.enum';
import { getDeepestRouteSnapshot, getPermissionString, isNullOrUndefined } from '@app/functions';
import { AlertService } from '@app/services';
import { StagesTreeStorageService } from '@app/services/stages-tree-storage.service';
import { CurrentUserState } from '@app/stores';
import { Store } from '@ngxs/store';
import { ResizeEvent } from 'angular-resizable-element';
import { merge, Observable, Subscription } from 'rxjs';
import { debounceTime, filter, map, mapTo, startWith, switchMap } from 'rxjs/operators';

import { LiveUpdatesService } from './services/live-updates.service';

@Component({
  selector: 'app-project-stages-page',
  templateUrl: './project-stages-page.component.html',
  styleUrls: ['./project-stages-page.component.scss'],
  encapsulation: ViewEncapsulation.Emulated,
  changeDetection: ChangeDetectionStrategy.OnPush,
  providers: [LiveUpdatesService]
})
export class ProjectStagesPageComponent implements OnDestroy {
  private subscription: Subscription;

  public tree$: Observable<PlaneTreeNode[]> = this.stagesTreeStorageService.tree$;

  public sidebarWidth: number = 1;
  public isReorderingMode$: Observable<boolean> = this.stagesTreeStorageService.mode.pipe(
    map(mode => mode === StagesTreeMode.Editing)
  );

  public isLoading$: Observable<boolean> = this.stagesTreeStorageService.isLoading;

  public readonly isEmpty$: Observable<boolean> = this.router.events.pipe(
    filter((event: RouterEvent) => event instanceof NavigationEnd),
    map(() => getDeepestRouteSnapshot(this.activatedRoute.snapshot)),
    startWith(getDeepestRouteSnapshot(this.activatedRoute.snapshot)),
    map((routeSnapshot: ActivatedRouteSnapshot) => isNullOrUndefined(routeSnapshot.params.stageId))
  );

  constructor(
    private readonly store: Store,
    private readonly router: Router,
    private readonly activatedRoute: ActivatedRoute,
    private readonly stagesTreeStorageService: StagesTreeStorageService,
    private readonly liveUpdatesService: LiveUpdatesService,
    private readonly alertService: AlertService
  ) {
    this.registerLiveUpdatesSubscription();
  }

  public startEditing(): void {
    this.stagesTreeStorageService.changeMode(StagesTreeMode.Editing);
  }

  public onResizeEnd(event: ResizeEvent): void {
    this.sidebarWidth = event.rectangle.right;
  }

  public applyFilter(value: string): void {
    this.stagesTreeStorageService.applyFilter(value);
  }

  public addStage(): void {
    this.stagesTreeStorageService.addStage();
  }

  public applyChanges(): void {
    this.stagesTreeStorageService.applyChanges();
  }

  public cancelChanges(): void {
    this.stagesTreeStorageService.cancelChanges();
  }

  public ngOnDestroy(): void {
    this.subscription.unsubscribe();
  }

  private registerLiveUpdatesSubscription(): void {
    const liveUpdatesNotification: () => Observable<void> = (): Observable<void> =>
      merge(this.liveUpdatesService.stageUpdate$, this.liveUpdatesService.projectUpdate$).pipe(
        debounceTime(500),
        mapTo(void 0)
      );

    this.subscription = this.store
      .select(
        CurrentUserState.hasTargetPermission(
          getPermissionString(PermissionName.Projects, PermissionType.Edit),
          getPermissionString(PermissionName.Stages, PermissionType.Edit)
        )
      )

      .pipe(
        filter(hasAccess => hasAccess),
        switchMap(() => liveUpdatesNotification())
      )
      .subscribe(() => this.notifyEconomicDataChange());
  }

  private notifyEconomicDataChange(): void {
    this.alertService.info('Экономические показатели изменены');
  }
}
