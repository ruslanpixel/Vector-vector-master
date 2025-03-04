import { ChangeDetectionStrategy, Component, Inject, OnDestroy } from '@angular/core';
import { DRAWER_DATA_TOKEN } from '@app/constants';
import {
  PermissionName,
  PermissionType,
  StageMarkDetailModel,
  StageMarkDetailTab,
  StageMarkDrawerData
} from '@app/declarations';
import { DrawerRef } from '@app/declarations/classes/common';
import { getPermissionString, isNullOrUndefined } from '@app/functions';
import { CurrentUserState, StageMarkDetailActions, StageMarkDetailState } from '@app/stores';
import { Store } from '@ngxs/store';
import { BehaviorSubject, Observable } from 'rxjs';
import { map } from 'rxjs/operators';

@Component({
  selector: 'app-stage-mark-detail',
  templateUrl: './stage-mark-detail.component.html',
  styleUrls: ['./stage-mark-detail.component.scss'],
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class StageMarkDetailComponent implements OnDestroy {
  public readonly selectedTabIndex$: BehaviorSubject<StageMarkDetailTab> = new BehaviorSubject(StageMarkDetailTab.Info);
  public readonly stageMarkDetailTab: typeof StageMarkDetailTab = StageMarkDetailTab;
  public readonly parametersTabIsAvailable$: Observable<boolean> = this.store.select(
    CurrentUserState.hasTargetPermission(
      getPermissionString(PermissionName.StageMarkParameterValues, PermissionType.Read)
    )
  );

  public readonly hasStageMarkDetailData$: Observable<boolean> = this.store
    .select(StageMarkDetailState)
    .pipe(map((stageMark: StageMarkDetailModel) => !isNullOrUndefined(stageMark)));

  constructor(
    @Inject(DrawerRef) private readonly drawerRef: DrawerRef,
    @Inject(DRAWER_DATA_TOKEN) public readonly drawerData: StageMarkDrawerData,
    private readonly store: Store
  ) {
    if (!isNullOrUndefined(this.drawerData.stageMarkId)) {
      this.store.dispatch(new StageMarkDetailActions.GetById(this.drawerData.stageMarkId));
    }
    if (!isNullOrUndefined(this.drawerData.tab)) {
      this.selectedTabIndex$.next(drawerData.tab);
    }
  }

  public ngOnDestroy(): void {
    this.store.dispatch(new StageMarkDetailActions.Clear());
  }

  public close(): void {
    this.drawerRef.close();
  }

  public selectTabIndex(index: number): void {
    this.selectedTabIndex$.next(index);
  }
}
