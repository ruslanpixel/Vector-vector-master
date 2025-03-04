import { ChangeDetectionStrategy, Component, ViewEncapsulation } from '@angular/core';
import {
  PermissionName,
  PermissionType,
  PlanningLegendProjectModel,
  PlanningLegendStageMarkModel,
  PlanningLegendStageModel,
  PlanningPageMode,
  PlanningRowData,
  StageMarkDrawerData,
  TaskDetailDrawerData
} from '@app/declarations';
import { PlanningLegendCellBase } from '@app/declarations/classes/abstract';
import { StageMarkDetailComponent } from '@app/drawers/stage-mark-detail';
import { TaskDetailComponent } from '@app/drawers/task-detail';
import { DrawersService } from '@app/features/drawer/services/drawers.service';
import { dateClearTime, filterTruthy, getPermissionString } from '@app/functions';
import { PlanningRowsService } from '@app/sections/planning-page/services/planning-rows.service';
import { PlanningTimeService } from '@app/sections/planning-page/services/planning-time.service';
import { AlertService } from '@app/services';
import { CurrentUserState, TaskDetailActions, TemplateTasksActions } from '@app/stores';
import { Store } from '@ngxs/store';
import { isBefore } from 'date-fns';
import { Observable } from 'rxjs';
import { map, take } from 'rxjs/operators';

@Component({
  selector: 'app-stage-mark-legend-cell',
  templateUrl: './stage-mark-legend-cell.component.html',
  styleUrls: ['./stage-mark-legend-cell.component.scss'],
  encapsulation: ViewEncapsulation.Emulated,
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class StageMarkLegendCellComponent extends PlanningLegendCellBase<PlanningLegendStageMarkModel> {
  public readonly hasStageMarksReadPermission$: Observable<boolean> = this.store.select(
    CurrentUserState.hasTargetPermission(getPermissionString(PermissionName.StageMarks, PermissionType.Read))
  );

  public readonly planningPageMode: typeof PlanningPageMode = PlanningPageMode;
  public readonly mode$: Observable<PlanningPageMode> = this.planningRowsService.mode$;

  constructor(
    private readonly store: Store,
    private readonly alertService: AlertService,
    private readonly drawersService: DrawersService,
    planningRowsService: PlanningRowsService,
    planningTimeService: PlanningTimeService
  ) {
    super(planningRowsService, planningTimeService);
  }

  public expansionToggle(): void {
    this.planningRowsService.toggleRowExpansion(this.rowId);
  }

  public openNewTaskDetails(): void {
    this.row$
      .pipe(
        take(1),
        map((row: PlanningRowData<PlanningLegendStageMarkModel>) => {
          const stage: PlanningLegendStageModel = row.parent.data;
          const project: PlanningLegendProjectModel = row.parent.parent.data;
          return [project, stage, row.data];
        })
      )
      .subscribe(
        ([project, stage, data]: [
          PlanningLegendProjectModel,
          PlanningLegendStageModel,
          PlanningLegendStageMarkModel
        ]) => {
          if (isBefore(dateClearTime(data.duration.end), dateClearTime(new Date()))) {
            this.alertService.error('Создание задачи недоступно, истёк период родительской задачи');
            return;
          }

          this.store.dispatch(
            new TaskDetailActions.SetNewState({
              projectId: project.projectId,
              projectName: project.projectName,
              stageId: stage.stageId,
              stageName: stage.stageName,
              stageMarkId: data.stageMarkId,
              stageMarkName: data.stageMarkName,
              stageMarkFullName: data.stageMarkFullName,
              stageMarkDuration: data.duration
            })
          );
          this.store.dispatch(new TemplateTasksActions.SetInitialState(data.markId));

          this.drawersService.open<TaskDetailComponent, TaskDetailDrawerData>(TaskDetailComponent, {
            data: {
              taskId: null,
              canEdit: true
            },
            float: 'right',
            closeOnBackdropClick: true,
            hasBackdrop: true
          });
        }
      );
  }

  public openStageMarkDetail(stageMarkId: string): void {
    this.hasStageMarksReadPermission$.pipe(take(1), filterTruthy()).subscribe(() => {
      const drawerData: StageMarkDrawerData = {
        stageMarkId,
        canEdit: false
      };

      this.drawersService.open<StageMarkDetailComponent, StageMarkDrawerData>(StageMarkDetailComponent, {
        data: drawerData,
        float: 'right',
        closeOnBackdropClick: true,
        hasBackdrop: true
      });
    });
  }
}
