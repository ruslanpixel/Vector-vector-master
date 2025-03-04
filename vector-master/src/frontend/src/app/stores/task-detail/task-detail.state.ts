import { Injectable } from '@angular/core';
import { VOID } from '@app/constants';
import { Duration, TaskDetailModel, TaskStatus, TaskUpdateModel } from '@app/declarations';
import { TaskPerformerModel } from '@app/declarations/models/task-performer.model';
import { createFakeId, mapToVoid, parseDateFromBackend } from '@app/functions';
import { TasksRequestsService } from '@app/services';
import { Action, State, StateContext } from '@ngxs/store';
import { Observable, of } from 'rxjs';
import { tap } from 'rxjs/operators';

import { TaskDetailActions } from './task-detail.actions';

@State<TaskDetailModel>({
  name: 'TaskDetail',
  defaults: null
})
@Injectable()
/** @deprecated @todo needs refactoring */
export class TaskDetailState {
  constructor(private readonly tasksRequestsService: TasksRequestsService) {}

  @Action(TaskDetailActions.SetNewState)
  public setNewState(
    context: StateContext<TaskDetailModel>,
    actionPayload: TaskDetailActions.SetNewState
  ): Observable<void> {
    const parsedStageMarkDuration: Duration = {
      start: parseDateFromBackend(actionPayload.data.stageMarkDuration.start),
      end: parseDateFromBackend(actionPayload.data.stageMarkDuration.end)
    };

    const newTaskDetail: TaskDetailModel = {
      taskId: createFakeId(),
      taskName: '',
      taskDescription: '',
      taskDuration: parsedStageMarkDuration,
      taskAggregateStatus: TaskStatus.New,
      performer: undefined,
      createdById: undefined,
      projectId: actionPayload.data.projectId,
      projectName: actionPayload.data.projectName,
      stageMarkId: actionPayload.data.stageMarkId,
      stageMarkName: actionPayload.data.stageMarkName,
      stageMarkDuration: parsedStageMarkDuration,
      path: [actionPayload.data.stageName],
      markDescription: '',
      isEditable: true,
      hasChangedAndDetachedUsers: false,
      datesInNewStatusCount: 0,
      detachedPerformers: undefined
    };

    context.setState(newTaskDetail);

    return of(VOID);
  }

  @Action(TaskDetailActions.GetDetails)
  public getDetails(
    context: StateContext<TaskDetailModel>,
    actionPayload: TaskDetailActions.GetDetails
  ): Observable<void> {
    return this.tasksRequestsService.getDetail(actionPayload.taskId).pipe(
      tap((task: TaskDetailModel) => context.setState(task)),
      mapToVoid()
    );
  }

  @Action(TaskDetailActions.SetStatus)
  public setStatus(
    context: StateContext<TaskDetailModel>,
    actionPayload: TaskDetailActions.SetStatus
  ): Observable<void> {
    const newStatus: TaskStatus = actionPayload.status;
    context.patchState({ taskAggregateStatus: newStatus });

    return of(VOID);
  }

  @Action(TaskDetailActions.SetName)
  public setName(context: StateContext<TaskDetailModel>, actionPayload: TaskDetailActions.SetName): Observable<void> {
    const newName: string = actionPayload.taskName;
    context.patchState({ taskName: newName.trim() });

    return of(VOID);
  }

  @Action(TaskDetailActions.SetPerformer)
  public setDuration(
    context: StateContext<TaskDetailModel>,
    actionPayload: TaskDetailActions.SetPerformer
  ): Observable<void> {
    const newPerformer: TaskPerformerModel = actionPayload.taskPerformer;
    context.patchState({ performer: newPerformer });

    return of(VOID);
  }

  @Action(TaskDetailActions.Update)
  public update(context: StateContext<TaskDetailModel>, actionPayload: TaskDetailActions.Update): Observable<void> {
    const updatedTask: TaskUpdateModel = actionPayload.task;
    context.patchState({
      taskName: updatedTask.name.trim(),
      taskDescription: updatedTask.description.trim(),
      taskDuration: updatedTask.duration,
      performer: updatedTask.performer
    });

    return of(VOID);
  }

  @Action(TaskDetailActions.Reset)
  public reset(context: StateContext<TaskDetailModel>): Observable<void> {
    context.setState(null);

    return of(VOID);
  }
}
