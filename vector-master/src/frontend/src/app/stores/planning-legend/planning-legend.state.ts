import { Injectable } from '@angular/core';
import { VOID } from '@app/constants';
import { TaskStatus } from '@app/declarations/enums';
import {
  PlanningLegendModel,
  PlanningLegendProjectModel,
  PlanningLegendStageMarkModel,
  PlanningLegendStageModel,
  PlanningLegendUserTaskModel
} from '@app/declarations/models';
import { isNullOrUndefined, tapError } from '@app/functions';
import { PlanningModifiedTimeService } from '@app/sections/planning-page/services/planning-modified-time.service';
import { AlertService, TasksRequestsService } from '@app/services';
import { Action, State, StateContext, Store } from '@ngxs/store';
import { Observable, of } from 'rxjs';

import { PlanningDataActions } from '../planning-data/planning-data.actions';
import { PlanningLegendActions } from './planning-legend.actions';

interface UpdatedData<T = unknown> {
  entityId: string;
  type: 'remove' | 'update';
  data: Partial<T>;
}

@State<PlanningLegendModel>({
  name: 'PlanningLegend',
  defaults: null
})
@Injectable()
export class PlanningLegendState {
  constructor(
    private readonly tasksRequestsService: TasksRequestsService,
    private readonly alertService: AlertService,
    private readonly planningModifiedTimeService: PlanningModifiedTimeService,
    private readonly store: Store
  ) {}

  @Action(PlanningLegendActions.Set)
  public getByDuration(
    context: StateContext<PlanningLegendModel>,
    actionPayload: PlanningLegendActions.Set
  ): Observable<void> {
    context.setState(actionPayload.legend);
    return of(VOID);
  }

  @Action(PlanningLegendActions.RemoveUserTask)
  public removeUserTask(
    context: StateContext<PlanningLegendModel>,
    actionPayload: PlanningLegendActions.RemoveUserTask
  ): Observable<void> {
    const legend: PlanningLegendModel = context.getState();

    const updatedData: UpdatedData<null> = {
      entityId: actionPayload.taskId,
      type: 'remove',
      data: null
    };

    const projects: PlanningLegendProjectModel[] = this.getProjects(legend.projects, updatedData);

    const updatedLegend: PlanningLegendModel = { projects };

    context.setState(updatedLegend);

    return this.tasksRequestsService.delete(actionPayload.taskId).pipe(
      tapError(() => {
        context.setState(legend);
        this.alertService.error('Не удалось удалить задачу');
      })
    );
  }

  @Action(PlanningLegendActions.AddUserTask)
  public addUserTask(
    context: StateContext<PlanningLegendModel>,
    actionPayload: PlanningLegendActions.AddUserTask
  ): Observable<void> {
    const legend: PlanningLegendModel = context.getState();
    if (isNullOrUndefined(legend)) {
      return of(VOID);
    }

    this.planningModifiedTimeService.modifiedTaskId = actionPayload.userTask.taskId;
    const updatedData: UpdatedData<PlanningLegendStageMarkModel> = {
      entityId: actionPayload.stageMarkId,
      type: 'update',
      data: {
        userTasks: [
          {
            ...actionPayload.userTask
          }
        ]
      }
    };

    const projects: PlanningLegendProjectModel[] = this.getProjects(legend.projects, updatedData);

    const updatedLegend: PlanningLegendModel = { projects };

    context.setState(updatedLegend);
    return of(VOID);
  }

  @Action(PlanningLegendActions.UpdateUserTask)
  public updateUserTask(
    context: StateContext<PlanningLegendModel>,
    actionPayload: PlanningLegendActions.UpdateUserTask
  ): Observable<void> {
    const legend: PlanningLegendModel = context.getState();
    if (isNullOrUndefined(legend)) {
      return of(VOID);
    }

    const updatedData: UpdatedData<PlanningLegendUserTaskModel> = {
      entityId: actionPayload.userTask.taskId,
      type: 'update',
      data: actionPayload.userTask
    };

    const projects: PlanningLegendProjectModel[] = this.getProjects(legend.projects, updatedData);

    const updatedLegend: PlanningLegendModel = { projects };

    this.planningModifiedTimeService.modifiedTaskId = actionPayload.userTask.taskId;
    context.setState(updatedLegend);
    return of(VOID);
  }

  @Action(PlanningLegendActions.UpdateUserTaskStatus)
  public updateUserTaskStatus(
    context: StateContext<PlanningLegendModel>,
    actionPayload: PlanningLegendActions.UpdateUserTaskStatus
  ): Observable<void> {
    const legend: PlanningLegendModel = context.getState();
    if (isNullOrUndefined(legend)) {
      return of(VOID);
    }

    const updatedData: UpdatedData<PlanningLegendUserTaskModel> = {
      entityId: actionPayload.taskId,
      type: 'update',
      data: {
        userTaskStatus: actionPayload.status
      }
    };

    const projects: PlanningLegendProjectModel[] = this.getProjects(legend.projects, updatedData);

    const updatedLegend: PlanningLegendModel = { projects };

    context.setState(updatedLegend);
    return of(VOID);
  }

  @Action(PlanningLegendActions.UpdateUserTaskDatesInNewStatusCount)
  public updateUserTaskDatesInNewStatusCount(
    context: StateContext<PlanningLegendModel>,
    actionPayload: PlanningLegendActions.UpdateUserTaskDatesInNewStatusCount
  ): Observable<void> {
    const legend: PlanningLegendModel = context.getState();
    if (isNullOrUndefined(legend)) {
      return of(VOID);
    }

    const updatedData: UpdatedData<PlanningLegendUserTaskModel> = {
      entityId: actionPayload.taskId,
      type: 'update',
      data: {
        datesInNewStatusCount: actionPayload.count
      }
    };

    const projects: PlanningLegendProjectModel[] = this.getProjects(legend.projects, updatedData);

    const updatedLegend: PlanningLegendModel = { projects };

    context.setState(updatedLegend);
    return of(VOID);
  }

  @Action(PlanningLegendActions.UpdateStageMarkStatus)
  public updateStageMarkStatus(
    context: StateContext<PlanningLegendModel>,
    actionPayload: PlanningLegendActions.UpdateStageMarkStatus
  ): Observable<void> {
    const legend: PlanningLegendModel = context.getState();
    if (isNullOrUndefined(legend)) {
      return of(VOID);
    }

    const updatedData: UpdatedData<PlanningLegendStageMarkModel> = {
      entityId: actionPayload.stageMarkId,
      type: 'update',
      data: {
        stageMarkStatus: actionPayload.status
      }
    };

    const projects: PlanningLegendProjectModel[] = this.getProjects(legend.projects, updatedData);

    const updatedLegend: PlanningLegendModel = { projects };

    context.setState(updatedLegend);
    return of(VOID);
  }

  @Action(PlanningLegendActions.Clear)
  public clear(context: StateContext<PlanningLegendModel>): Observable<void> {
    context.setState(null);
    return of(VOID);
  }

  private getProjects(
    projects: PlanningLegendProjectModel[],
    updatedData: UpdatedData = null
  ): PlanningLegendProjectModel[] {
    return projects.map((project: PlanningLegendProjectModel) => {
      const stages: PlanningLegendStageModel[] = this.getStages(project.stages, updatedData);

      const convertedProject: PlanningLegendProjectModel = {
        ...project,
        stages
      };

      if (!PlanningLegendState.updatedDataIsProject(updatedData, convertedProject.projectId)) {
        return convertedProject;
      }

      return {
        ...convertedProject,
        ...updatedData.data
      };
    });
  }

  private getStages(stages: PlanningLegendStageModel[], updatedData: UpdatedData): PlanningLegendStageModel[] {
    return stages.map((stage: PlanningLegendStageModel) => {
      const stageMarks: PlanningLegendStageMarkModel[] = this.getStageMarks(stage.stageMarks, updatedData);
      const convertedStage: PlanningLegendStageModel = {
        ...stage,
        stageMarks
      };

      if (!PlanningLegendState.updatedDataIsStage(updatedData, convertedStage.stageId)) {
        return convertedStage;
      }

      return {
        ...convertedStage,
        ...updatedData.data
      };
    });
  }

  private getStageMarks(
    stageMarks: PlanningLegendStageMarkModel[],
    updatedData: UpdatedData
  ): PlanningLegendStageMarkModel[] {
    return stageMarks.map((stageMark: PlanningLegendStageMarkModel) => {
      const userTasks: PlanningLegendUserTaskModel[] = this.getUserTasks(stageMark.userTasks, updatedData);

      const convertedStageMark: PlanningLegendStageMarkModel = {
        ...stageMark,
        userTasks
      };

      if (!PlanningLegendState.updatedDataIsStageMark(updatedData, convertedStageMark.stageMarkId)) {
        return convertedStageMark;
      }

      const updatedUserTasks: PlanningLegendUserTaskModel[] = !isNullOrUndefined(updatedData.data.userTasks)
        ? [...convertedStageMark.userTasks, ...updatedData.data.userTasks]
        : convertedStageMark.userTasks;

      return {
        ...convertedStageMark,
        ...updatedData.data,
        userTasks: updatedUserTasks
      };
    });
  }

  private getUserTasks(
    userTasks: PlanningLegendUserTaskModel[],
    updatedData: UpdatedData
  ): PlanningLegendUserTaskModel[] {
    return userTasks.reduce((converted: PlanningLegendUserTaskModel[], userTask: PlanningLegendUserTaskModel) => {
      if (updatedData?.type === 'remove' && userTask?.taskId === updatedData.entityId) {
        return converted;
      }

      if (!PlanningLegendState.updatedDataIsUserTask(updatedData, userTask.taskId)) {
        converted.push(userTask);
        return converted;
      }

      if (updatedData.data.userId !== userTask.userId) {
        if (userTask.userTaskStatus === TaskStatus.New) {
          this.store.dispatch(new PlanningDataActions.ClearUserTaskTime(userTask.userId, userTask.userTaskId));
        }
        if (userTask.userTaskStatus === TaskStatus.Paused) {
          this.store.dispatch(
            new PlanningDataActions.ClearUserTaskTime(userTask.userId, userTask.userTaskId, new Date())
          );
        }
      }

      converted.push({
        ...userTask,
        ...updatedData.data
      });
      return converted;
    }, []);
  }

  private static updatedDataIsProject(
    updatedData: UpdatedData,
    projectId: string
  ): updatedData is UpdatedData<PlanningLegendProjectModel> {
    return updatedData?.entityId === projectId;
  }

  private static updatedDataIsStage(
    updatedData: UpdatedData,
    stageId: string
  ): updatedData is UpdatedData<PlanningLegendStageModel> {
    return updatedData?.entityId === stageId;
  }

  private static updatedDataIsStageMark(
    updatedData: UpdatedData,
    stageMarkId: string
  ): updatedData is UpdatedData<PlanningLegendStageMarkModel> {
    return updatedData?.entityId === stageMarkId;
  }

  private static updatedDataIsUserTask(
    updatedData: UpdatedData,
    taskId: string
  ): updatedData is UpdatedData<PlanningLegendUserTaskModel> {
    return updatedData?.entityId === taskId;
  }
}
