import { AsyncPipe } from '@angular/common';
import {
  ChangeDetectionStrategy,
  Component,
  ElementRef,
  EventEmitter,
  OnDestroy,
  Output,
  ViewChild
} from '@angular/core';
import {
  AbstractControl,
  AsyncValidatorFn,
  FormControl,
  FormGroup,
  ValidationErrors,
  Validators
} from '@angular/forms';
import { DESCRIPTION_MAX_LENGTH } from '@app/constants';
import { TITLE_MAX_LENGTH } from '@app/constants/title-max-length.const';
import { Duration, TaskDetailModel, TaskModel, TaskUpdateModel, TemplateTask, ValuePair } from '@app/declarations';
import { TaskStatus } from '@app/declarations/enums/task-status.enum';
import { CreateMarkTaskModel } from '@app/declarations/models/create-mark-task.model';
import { PerformerSelectComponent } from '@app/drawers/performer-select';
import { TaskDetailService } from '@app/drawers/task-detail/services/task-detail.service';
import { DrawersService } from '@app/features/drawer/services/drawers.service';
import { dateClearTime, isFakeId, isNonEmptyArray, isNullOrUndefined } from '@app/functions';
import { notNil } from '@app/functions/rxjs-operators/not-nil';
import { convertDateForBackend } from '@app/functions/time-converter.function';
import { trimmedStringLengthValidator } from '@app/functions/validators';
import { durationValidator } from '@app/functions/validators/duration.valudator';
import { AlertService, MarkTasksRequestsService, StageMarksRequestsService, TasksRequestsService } from '@app/services';
import { CurrentUserState, PlanningLegendActions, TaskDetailActions } from '@app/stores';
import { PerformerSelectActions } from '@app/stores/performer-select/performer-select.actions';
import { Store } from '@ngxs/store';
import { BehaviorSubject, combineLatest, Observable, Subscription } from 'rxjs';
import { catchError, filter, first, map, shareReplay, switchMap, take, withLatestFrom } from 'rxjs/operators';

import { TaskHistoryItemType } from '../../../../declarations/enums/task-history-item-type.enum';
import { TaskDetailDescriptionChangedModel } from '../../../../declarations/models/task-detail-description-changed.model';
import { TaskDetailNameChangedModel } from '../../../../declarations/models/task-detail-name-changed.model';
import { TaskDetailPeriodChangedModel } from '../../../../declarations/models/task-detail-period-changed.model';
import { TaskDetailUserAttachedModel } from '../../../../declarations/models/task-detail-user-attached.model';
import { TaskDetailUserChangedModel } from '../../../../declarations/models/task-detail-user-changed.model';
import { TaskDetailUserDetachedModel } from '../../../../declarations/models/task-detail-user-detached.model';
import { TaskDetailHistoryStorageService } from '../../services/task-detail-history-storage.service';

interface TaskDetailFormModel {
  taskName: string;
  taskDescription: string;
  taskDuration: Duration;
}

enum EditingMode {
  New,
  Enabled,
  Disabled
}

/** @deprecated @todo needs refactoring */
@Component({
  selector: 'app-task-detail-info',
  templateUrl: './task-detail-info.component.html',
  styleUrls: ['./task-detail-info.component.scss'],
  changeDetection: ChangeDetectionStrategy.OnPush,
  providers: [AsyncPipe]
})
export class TaskDetailInfoComponent implements OnDestroy {
  @ViewChild('taskName') private readonly taskNameTextarea: ElementRef;
  @Output() public close: EventEmitter<void> = new EventEmitter<void>();

  public titleMaxLength: number = TITLE_MAX_LENGTH;
  private readonly allowedTaskNames$: BehaviorSubject<string[]> = new BehaviorSubject([]);

  public form: FormGroup = new FormGroup({
    taskName: new FormControl(
      '',
      [Validators.required, trimmedStringLengthValidator(1, TITLE_MAX_LENGTH)],
      [this.getAllowedNameValidator()]
    ),
    taskDescription: new FormControl('', trimmedStringLengthValidator(0, DESCRIPTION_MAX_LENGTH)),
    taskDuration: new FormControl('', [Validators.required, durationValidator()])
  });

  public get formTaskNameTrimmedLength(): number {
    return this.form.controls['taskName'].value.trim().length;
  }

  public readonly task$: Observable<TaskDetailModel> = this.taskDetailService.taskDetail$;
  public readonly isEditingMode$: BehaviorSubject<EditingMode> = new BehaviorSubject<EditingMode>(EditingMode.Disabled);
  public readonly EditingMode: typeof EditingMode = EditingMode;
  public readonly TaskStatus: typeof TaskStatus = TaskStatus;
  private editingTask: TaskDetailModel = null;

  public readonly templateTaskPairs$: Observable<ValuePair[]> = combineLatest([
    this.taskDetailService.templateTasks$.pipe(notNil()),
    this.allowedTaskNames$
  ]).pipe(
    map(([templateTasks, allowedTaskNames]: [TemplateTask[], string[]]) =>
      templateTasks.reduce((valuePairs: ValuePair[], templateTask: TemplateTask) => {
        const templateTaskPair: ValuePair = { id: templateTask.name, value: templateTask.name };
        const taskNameExists: boolean = allowedTaskNames.some(allowedTaskName => allowedTaskName === templateTask.name);
        if (!taskNameExists) {
          valuePairs.push(templateTaskPair);
        }
        return valuePairs;
      }, [])
    ),
    shareReplay(1)
  );
  public readonly areAvailableTemplateTasksExists$: Observable<boolean> = this.templateTaskPairs$.pipe(
    map(isNonEmptyArray)
  );
  public readonly canChangeStatus$: Observable<boolean>;

  private readonly subscription: Subscription = new Subscription();

  public readonly canGlobalEdit: boolean = this.taskDetailService.canGlobalEdit;
  constructor(
    stageMarkRequestService: StageMarksRequestsService,
    private readonly taskDetailService: TaskDetailService,
    private readonly taskDetailHistoryStorageService: TaskDetailHistoryStorageService,
    private readonly tasksRequestsService: TasksRequestsService,
    private readonly alertService: AlertService,
    private readonly markTasksRequestsService: MarkTasksRequestsService,
    private readonly drawersService: DrawersService,
    private readonly store: Store
  ) {
    this.subscription.add(this.setFormValues()).add(this.editIfNewTask());
    this.handleTaskDurationSelect();
    this.templateTaskPairs$.subscribe();

    this.canChangeStatus$ = combineLatest([
      this.task$,
      this.store.select(CurrentUserState.userId()),
      this.isEditingMode$
    ]).pipe(
      map(([task, currentUserId, isEditingMode]) => {
        if (isNullOrUndefined(task.performer)) {
          return false;
        }
        return task.performer.userId === currentUserId && isEditingMode === EditingMode.Disabled;
      })
    );

    this.taskDetailService.stageMarkId$
      .pipe(
        notNil(),
        first(),
        switchMap(stageMarkId => {
          return stageMarkRequestService.getTasksNames(stageMarkId);
        })
      )
      .subscribe((allowedTaskNames: string[]) => {
        this.allowedTaskNames$.next(allowedTaskNames);
      });
  }

  public ngOnDestroy(): void {
    this.store.dispatch(new PerformerSelectActions.Clear());
    this.subscription.unsubscribe();
  }

  public edit(): void {
    this.task$.pipe(take(1)).subscribe((task: TaskDetailModel) => {
      this.isEditingMode$.next(EditingMode.Enabled);
      this.editingTask = task;
    });
  }

  public save(): void {
    this.isEditingMode$.next(EditingMode.Disabled);

    this.task$
      .pipe(
        first(),
        withLatestFrom(this.store.select(CurrentUserState.userId())),
        switchMap(([task, currentUserId]) => {
          const savedTaskUpdate: TaskUpdateModel = {
            id: task.taskId,
            name: task.taskName,
            description: task.taskDescription,
            duration: task.taskDuration,
            performer: task.performer
          };

          const formModel: TaskDetailFormModel = this.form.value as TaskDetailFormModel;

          const taskUpdate: TaskUpdateModel = {
            id: task.taskId,
            name: formModel.taskName.trim(),
            description: formModel.taskDescription.trim(),
            duration: formModel.taskDuration,
            performer: task.performer
          };

          this.taskDetailService.update(taskUpdate);
          return this.tasksRequestsService.put(task.taskId, taskUpdate).pipe(
            catchError(() => {
              this.taskDetailService.update(savedTaskUpdate);
              throw 'Не удалось обновить задачу' as string;
            }),
            switchMap(() => this.tasksRequestsService.getDetail(task.taskId)),
            map((updatedTask: TaskDetailModel): [TaskDetailModel, string] => [updatedTask, currentUserId])
          );
        })
      )
      .subscribe({
        next: ([updatedTask, userId]): void => {
          this.updateHistory(this.editingTask, updatedTask, userId);
          this.editingTask = null;
          this.store.dispatch([
            new PlanningLegendActions.UpdateUserTask({
              taskId: updatedTask.taskId,
              taskName: updatedTask.taskName,
              duration: updatedTask.taskDuration,
              userId: updatedTask.performer?.userId,
              teamId: updatedTask.performer?.teamId,
              userTaskId: updatedTask.performer?.userTaskId,
              userTaskStatus: updatedTask.taskAggregateStatus,
              hasChangedAndDetachedUsers: updatedTask.hasChangedAndDetachedUsers,
              datesInNewStatusCount: updatedTask.datesInNewStatusCount
            }),
            new TaskDetailActions.SetStatus(updatedTask.taskAggregateStatus)
          ]);
        },
        error: (message: string): void => this.alertService.error(message)
      });
  }

  public create(): void {
    this.isEditingMode$.next(EditingMode.Disabled);

    const formModel: TaskDetailFormModel = this.form.value as TaskDetailFormModel;

    this.task$
      .pipe(
        first(),
        switchMap((task: TaskDetailModel) => {
          const newTask: CreateMarkTaskModel = {
            name: formModel.taskName.trim(),
            description: formModel.taskDescription.trim(),
            startDate: convertDateForBackend(formModel.taskDuration.start),
            endDate: convertDateForBackend(formModel.taskDuration.end),
            performer: isNullOrUndefined(task.performer) ? null : task.performer
          };

          return this.markTasksRequestsService
            .post(task.stageMarkId, newTask)
            .pipe(switchMap((createdTask: TaskModel) => this.tasksRequestsService.getDetail(createdTask.id)));
        })
      )
      .subscribe((createdTask: TaskDetailModel) => {
        this.store.dispatch(
          new PlanningLegendActions.AddUserTask(
            {
              taskId: createdTask.taskId,
              taskName: createdTask.taskName,
              duration: createdTask.taskDuration,
              userId: createdTask.performer?.userId,
              teamId: createdTask.performer?.teamId,
              userTaskId: createdTask.performer?.userTaskId,
              userTaskStatus: createdTask.taskAggregateStatus,
              hasChangedAndDetachedUsers: createdTask.hasChangedAndDetachedUsers,
              datesInNewStatusCount: createdTask.datesInNewStatusCount
            },
            createdTask.stageMarkId
          )
        );
      });
    this.close.emit();
  }

  public handleTemplateSelect(value: string): void {
    this.form.get('taskName').setValue(value);
    this.store.dispatch(new TaskDetailActions.SetName(value));
    setTimeout(() => {
      this.taskNameTextarea.nativeElement.focus();
    }, 0);
  }

  public handleTaskDurationSelect(): void {
    this.subscription.add(
      this.form
        .get('taskDuration')
        .valueChanges.pipe(
          filter(() => isNullOrUndefined(this.form.get('taskDuration').errors)),
          withLatestFrom(this.task$.pipe(notNil()))
        )
        .subscribe(([changedTaskDuration, task]: [Duration, TaskDetailModel]) =>
          this.store.dispatch(
            new PerformerSelectActions.SetInitialState(
              task.stageMarkId,
              changedTaskDuration,
              isNullOrUndefined(task.performer) ? null : task.performer.userId
            )
          )
        )
    );
  }

  public openPerformerSelect(): void {
    this.fillPerformerStore();
    this.drawersService.open(PerformerSelectComponent, {
      float: 'left',
      hasBackdrop: true,
      closeOnBackdropClick: true,
      data: null
    });
  }

  public setEmptyPerformer(): void {
    this.store.dispatch(new TaskDetailActions.SetPerformer(null));
  }

  private setFormValues(): Subscription {
    return this.task$.pipe(notNil(), first()).subscribe((task: TaskDetailModel) => {
      const isNewTask: boolean = isFakeId(task.taskId);
      const today: Date = dateClearTime(new Date());

      const formModel: TaskDetailFormModel = {
        taskName: task.taskName,
        taskDescription: task.taskDescription,
        taskDuration: isNewTask ? { start: today, end: task.taskDuration.end } : task.taskDuration
      };
      this.form.setValue(formModel);
    });
  }

  private fillPerformerStore(): void {
    const formModel: TaskDetailFormModel = this.form.value as TaskDetailFormModel;
    this.task$
      .pipe(notNil(), first())
      .subscribe((task: TaskDetailModel) =>
        this.store.dispatch(
          new PerformerSelectActions.SetInitialState(
            task.stageMarkId,
            formModel.taskDuration,
            isNullOrUndefined(task.performer) ? null : task.performer.userId
          )
        )
      );
  }

  private editIfNewTask(): Subscription {
    return this.task$.pipe(notNil()).subscribe((task: TaskDetailModel) => {
      if (isFakeId(task.taskId)) {
        this.isEditingMode$.next(EditingMode.New);
      }
    });
  }

  private updateHistory(task: TaskDetailModel, updatedTask: TaskDetailModel, userId: string): void {
    if (task.taskName !== updatedTask.taskName) {
      const data: TaskDetailNameChangedModel = {
        oldName: task.taskName,
        newName: updatedTask.taskName
      };

      this.taskDetailHistoryStorageService.add(userId, TaskHistoryItemType.NameChanged, data);
    }

    if (task.taskDescription !== updatedTask.taskDescription) {
      const data: TaskDetailDescriptionChangedModel = {
        oldDescription: task.taskDescription,
        newDescription: updatedTask.taskDescription
      };

      this.taskDetailHistoryStorageService.add(userId, TaskHistoryItemType.DescriptionChanged, data);
    }

    const taskDurationStartChanged: boolean =
      task.taskDuration.start.valueOf() !== updatedTask.taskDuration.start.valueOf();
    const taskDurationEndChanged: boolean = task.taskDuration.end.valueOf() !== updatedTask.taskDuration.end.valueOf();

    if (taskDurationStartChanged || taskDurationEndChanged) {
      const data: TaskDetailPeriodChangedModel = {
        oldPeriod: task.taskDuration,
        newPeriod: updatedTask.taskDuration
      };

      this.taskDetailHistoryStorageService.add(userId, TaskHistoryItemType.PeriodChanged, data);
    }

    if (isNullOrUndefined(task.performer) && task.performer?.userId !== updatedTask.performer?.userId) {
      const data: TaskDetailUserAttachedModel = {
        newPerformerId: updatedTask.performer.userId,
        userTaskId: updatedTask.performer.userTaskId
      };

      this.taskDetailHistoryStorageService.add(userId, TaskHistoryItemType.UserAttached, data);
    }

    if (
      !isNullOrUndefined(task.performer) &&
      !isNullOrUndefined(updatedTask.performer) &&
      task.performer.userId !== updatedTask.performer.userId
    ) {
      const data: TaskDetailUserChangedModel = {
        oldPerformerId: task.performer.userId,
        newPerformerId: updatedTask.performer.userId,
        oldUserTaskId: task.performer.userTaskId,
        newUserTaskId: updatedTask.performer.userTaskId
      };

      this.taskDetailHistoryStorageService.add(userId, TaskHistoryItemType.UserChanged, data);
    }

    if (isNullOrUndefined(updatedTask.performer) && task.performer?.userId !== updatedTask.performer?.userId) {
      const data: TaskDetailUserDetachedModel = {
        oldPerformerId: task.performer.userId,
        userTaskId: task.performer.userTaskId
      };

      this.taskDetailHistoryStorageService.add(userId, TaskHistoryItemType.UserDetached, data);
    }
  }

  private getAllowedNameValidator(): AsyncValidatorFn {
    return (control: AbstractControl): Observable<ValidationErrors | null> => {
      const trimmedValue: any = isNullOrUndefined(control.value) ? '' : control.value.trim();

      return this.allowedTaskNames$.pipe(
        take(1),
        withLatestFrom(this.isEditingMode$),
        map(([allowedTaskNames, isEditingMode]: [string[], EditingMode]) => {
          if (isEditingMode === EditingMode.Enabled) {
            const currentTaskName: string = this.editingTask.taskName;
            allowedTaskNames = allowedTaskNames.filter(allowedTaskName => allowedTaskName !== currentTaskName);
          }
          const taskNameExists: boolean = allowedTaskNames.some(allowedTaskName => allowedTaskName === trimmedValue);
          return taskNameExists ? { taskNameExsists: true } : null;
        })
      );
    };
  }
}
