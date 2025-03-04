import { ComponentType } from '@angular/cdk/portal';
import { AsyncPipe } from '@angular/common';
import { ChangeDetectionStrategy, Component, OnInit, ViewEncapsulation } from '@angular/core';
import {
  AcceptStatus,
  ActualTimeStatus,
  ConfirmModalData,
  PermissionName,
  PermissionType,
  PlanningLegendUserTaskModel,
  PlanningRowData,
  TaskDetailDatesFilterData,
  TaskDetailDrawerData,
  TaskDetailTab,
  TaskStatus
} from '@app/declarations';
import { PlanningLegendCellBase } from '@app/declarations/classes/abstract';
import { TaskDetailComponent } from '@app/drawers/task-detail';
import { DrawersService } from '@app/features/drawer/services/drawers.service';
import { ModalsService } from '@app/features/modal/services/modals.service';
import { filterTruthy, getPermissionString, isNullOrUndefined } from '@app/functions';
import { ConfirmModalComponent, MessageModalComponent } from '@app/modals';
import { PlanningRowsService } from '@app/sections/planning-page/services/planning-rows.service';
import { PlanningTimeService } from '@app/sections/planning-page/services/planning-time.service';
import { CurrentUserState, PlanningLegendActions } from '@app/stores';
import { Store } from '@ngxs/store';
import { forkJoin, Observable } from 'rxjs';
import { filter, map, switchMap, take, withLatestFrom } from 'rxjs/operators';

@Component({
  selector: 'app-user-task-legend-cell',
  templateUrl: './user-task-legend-cell.component.html',
  styleUrls: ['./user-task-legend-cell.component.scss'],
  encapsulation: ViewEncapsulation.Emulated,
  changeDetection: ChangeDetectionStrategy.OnPush,
  providers: [AsyncPipe]
})
export class UserTaskLegendCellComponent extends PlanningLegendCellBase<PlanningLegendUserTaskModel> implements OnInit {
  public readonly hasTasksReadPermission$: Observable<boolean> = this.store.select(
    CurrentUserState.hasTargetPermission(getPermissionString(PermissionName.Tasks, PermissionType.Read))
  );

  public readonly hasTasksDatesReasPermission$: Observable<boolean> = this.store.select(
    CurrentUserState.hasTargetPermission(getPermissionString(PermissionName.TaskDates, PermissionType.Read))
  );

  public canDeleteTask$: Observable<boolean>;
  public hasNewAcceptance$: Observable<boolean>;

  public readonly defaultNewDatesFilterState: TaskDetailDatesFilterData = {
    status: AcceptStatus.New,
    actualTime: ActualTimeStatus.HasActualMinutes
  };

  constructor(
    private readonly store: Store,
    private readonly drawersService: DrawersService,
    private readonly modalsService: ModalsService,

    planningRowsService: PlanningRowsService,
    planningTimeService: PlanningTimeService
  ) {
    super(planningRowsService, planningTimeService);
  }

  public ngOnInit(): void {
    super.ngOnInit();

    this.canDeleteTask$ = this.row$.pipe(
      map(
        (row: PlanningRowData<PlanningLegendUserTaskModel>) =>
          isNullOrUndefined(row.data.userId) && row.data.userTaskStatus === TaskStatus.New
      )
    );
    this.hasNewAcceptance$ = this.row$.pipe(
      map((row: PlanningRowData<PlanningLegendUserTaskModel>) => row.data.datesInNewStatusCount > 0)
    );
  }

  public removeUserTask(): void {
    const confirmResult$: Observable<boolean> = this.row$.pipe(
      take(1),
      withLatestFrom(this.canDeleteTask$),
      filter(([_, canDeleteTask]: [PlanningRowData<PlanningLegendUserTaskModel>, boolean]) => canDeleteTask),
      switchMap(([row, _]: [PlanningRowData<PlanningLegendUserTaskModel>, boolean]) => {
        const modal: ComponentType<MessageModalComponent | ConfirmModalComponent> = row.data.hasChangedAndDetachedUsers
          ? MessageModalComponent
          : ConfirmModalComponent;

        const message: string = 'Эту задачу нельзя удалить потому что по ней уже была проведена работа';

        const confirmModalData: ConfirmModalData = {
          message: `Удалить "${row.data.taskName}"?`,
          confirmButtonText: 'Подтвердить',
          confirmButtonColor: 'normal',
          cancelButtonText: 'Отмена'
        };

        const data: string | ConfirmModalData = row.data.hasChangedAndDetachedUsers ? message : confirmModalData;

        return this.modalsService.open<
          MessageModalComponent | ConfirmModalComponent,
          string | ConfirmModalData,
          boolean
        >(modal, {
          closeOnBackdropClick: true,
          hasBackdrop: true,
          data
        });
      })
    );

    confirmResult$
      .pipe(
        filterTruthy(),
        switchMap(() => this.row$.pipe(take(1)))
      )
      .subscribe((row: PlanningRowData<PlanningLegendUserTaskModel>) => {
        this.store.dispatch(new PlanningLegendActions.RemoveUserTask(row.data.taskId));
      });
  }

  public openTaskDetailsTaskDates(): void {
    forkJoin([this.hasTasksReadPermission$.pipe(take(1)), this.hasTasksDatesReasPermission$.pipe(take(1))])
      .pipe(
        map(
          ([hasTasksReadPermission, hasTasksDatesReasPermission]: [boolean, boolean]) =>
            hasTasksReadPermission && hasTasksDatesReasPermission
        ),
        filterTruthy(),
        switchMap(() => this.row$.pipe(take(1)))
      )
      .subscribe((row: PlanningRowData<PlanningLegendUserTaskModel>) =>
        this.openTaskDrawer(row, TaskDetailTab.TaskDates, this.defaultNewDatesFilterState)
      );
  }

  public openTaskDetails(): void {
    this.hasTasksReadPermission$
      .pipe(
        take(1),
        filterTruthy(),
        switchMap(() => this.row$.pipe(take(1)))
      )
      .subscribe((row: PlanningRowData<PlanningLegendUserTaskModel>) => this.openTaskDrawer(row));
  }

  private openTaskDrawer(
    row: PlanningRowData<PlanningLegendUserTaskModel>,
    tab: TaskDetailTab = null,
    taskDatesFilterData: TaskDetailDatesFilterData = null
  ): void {
    this.drawersService.open<TaskDetailComponent, TaskDetailDrawerData>(TaskDetailComponent, {
      data: {
        taskId: row.data.taskId,
        canEdit: true,
        tab,
        filters: taskDatesFilterData
      },
      float: 'right',
      closeOnBackdropClick: true,
      hasBackdrop: true
    });
  }
}
