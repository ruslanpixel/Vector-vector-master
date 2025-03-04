import { Injectable } from '@angular/core';
import {
  ChangeUserTaskStatusModel,
  ChecklistIterationShortModel,
  TaskDetailModel,
  TaskStatus,
  TaskUpdateModel,
  TemplateTask
} from '@app/declarations';
import { filterNotNil, isFakeId } from '@app/functions';
import { TasksRequestsService } from '@app/services';
import { WorkingGroupUpdateDataService } from '@app/services/working-group-update-data.service';
import { PlanningLegendActions, TemplateTasksState } from '@app/stores';
import { TaskDetailActions, TaskDetailState } from '@app/stores/task-detail';
import { Store } from '@ngxs/store';
import { BehaviorSubject, Observable, Subject } from 'rxjs';
import { distinctUntilKeyChanged, filter, first, map, shareReplay, switchMap } from 'rxjs/operators';

@Injectable({
  providedIn: 'root'
})
export class TaskDetailService {
  public readonly taskDetail$: Observable<TaskDetailModel> = this.store.select(TaskDetailState).pipe(filterNotNil());
  public readonly templateTasks$: Observable<TemplateTask[]> = this.store
    .select(TemplateTasksState)
    .pipe(shareReplay(1));

  public readonly isLoading$: BehaviorSubject<boolean> = new BehaviorSubject<boolean>(false);
  public readonly setStatusAction$: Subject<ChangeUserTaskStatusModel> = new Subject<ChangeUserTaskStatusModel>();
  public readonly updateAction$: Subject<TaskUpdateModel> = new Subject<TaskUpdateModel>();
  public readonly currentTaskId$: Observable<string> = this.taskDetail$.pipe(
    distinctUntilKeyChanged('taskId'),
    map((taskDetail: TaskDetailModel) => taskDetail.taskId)
  );

  public readonly stageMarkId$: Observable<string> = this.taskDetail$.pipe(
    filterNotNil(),
    map((taskDetail: TaskDetailModel) => taskDetail.stageMarkId)
  );

  public readonly checklistIterations$: Observable<ChecklistIterationShortModel[]> = this.currentTaskId$.pipe(
    filterNotNil(),
    filter((taskId: string) => !isFakeId(taskId)),
    switchMap((taskId: string) => this.tasksRequestsService.getIterations(taskId))
  );

  public canGlobalEdit: boolean = false;

  constructor(
    private readonly store: Store,
    private readonly tasksRequestsService: TasksRequestsService,
    private readonly workingGroupUpdateDataService: WorkingGroupUpdateDataService
  ) {}

  public setStatusFromChecklist(status: TaskStatus): void {
    this.taskDetail$.pipe(first()).subscribe((task: TaskDetailModel) => {
      const chengeStatusAction: ChangeUserTaskStatusModel = {
        taskId: task.taskId,
        userTaskId: task.performer.userTaskId,
        status,
        oldStatus: TaskStatus.InReview
      };
      this.setStatus(chengeStatusAction);
    });
  }

  public setStatus(statusChangeAction: ChangeUserTaskStatusModel): void {
    this.store.dispatch([
      new TaskDetailActions.SetStatus(statusChangeAction.status),
      new PlanningLegendActions.UpdateUserTaskStatus(statusChangeAction.taskId, statusChangeAction.status)
    ]);
    this.setStatusAction$.next(statusChangeAction);
    this.workingGroupUpdateDataService.updateTaskStatus$.next({
      taskId: statusChangeAction.taskId,
      status: statusChangeAction.status
    });
  }

  public update(task: TaskUpdateModel): void {
    this.store.dispatch(new TaskDetailActions.Update(task));
    this.updateAction$.next(task);
  }
}
