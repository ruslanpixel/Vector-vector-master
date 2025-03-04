import {
  AfterViewChecked,
  ChangeDetectionStrategy,
  Component,
  Host,
  Input,
  OnDestroy,
  ViewChild,
  ViewEncapsulation
} from '@angular/core';
import { FormControl } from '@angular/forms';
import {
  AcceptStatus,
  ActualTimeMultipleModel,
  TaskDateCommentsModalData,
  TaskDateModel,
  TaskDateWithDaysOffset,
  TaskDetailModel
} from '@app/declarations';
import { ModalsService } from '@app/features/modal/services/modals.service';
import { dateClearTime, isNullOrUndefined, mapToVoid } from '@app/functions';
import { TaskDateCommentsModalComponent } from '@app/modals';
import { CalendarService, UserTasksRequestsService } from '@app/services';
import { CurrentUserState, TaskDetailDatesActions, TaskDetailState } from '@app/stores';
import { DroppableComponent } from '@meistersoft/pupakit';
import { Store } from '@ngxs/store';
import { addDays, isSameDay } from 'date-fns';
import { BehaviorSubject, Observable, ReplaySubject, Subscription } from 'rxjs';
import { distinctUntilChanged, filter, map, shareReplay, switchMap, take, tap, withLatestFrom } from 'rxjs/operators';

import { TaskDetailDatesChangePermissionsService } from '../../services';
import { TaskDatesComponent } from '../task-dates/task-dates.component';

@Component({
  selector: 'app-task-date',
  templateUrl: './task-date.component.html',
  styleUrls: ['./task-date.component.scss'],
  encapsulation: ViewEncapsulation.Emulated,
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class TaskDateComponent implements AfterViewChecked, OnDestroy {
  @ViewChild('droppable') public dropapble: DroppableComponent;
  private droppableInited: boolean = false;

  private readonly taskDetail$: Observable<TaskDetailModel> = this.store.select(TaskDetailState);

  public readonly acceptStatus: typeof AcceptStatus = AcceptStatus;
  public readonly timeSelectorControl: FormControl = new FormControl();

  private readonly daysOffset$: ReplaySubject<number> = new ReplaySubject(1);

  @Input() public set daysOffset(value: number) {
    this.daysOffset$.next(value);
  }

  public readonly taskDate$: Observable<TaskDateModel> = this.daysOffset$.pipe(
    switchMap((daysOffset: number) =>
      this.taskDatesComponent.taskDates$.pipe(
        map((taskDates: TaskDateWithDaysOffset[]) => {
          const foundTaskDate: TaskDateModel = taskDates.find(
            (taskDate: TaskDateWithDaysOffset) => taskDate.daysOffset === daysOffset
          );
          if (!isNullOrUndefined(foundTaskDate)) {
            return foundTaskDate;
          }
          return this.getDefaultTaskDate(daysOffset);
        })
      )
    ),
    shareReplay(1)
  );

  public readonly timeSelectorMaxMinutes$: BehaviorSubject<number> = new BehaviorSubject(0);

  public readonly isCurrentDay$: Observable<boolean> = this.taskDate$.pipe(
    map((taskDate: TaskDateModel) => isSameDay(new Date(), taskDate.date))
  );

  public readonly isDayOff$: Observable<boolean> = this.taskDate$.pipe(
    switchMap((taskDate: TaskDateModel) => this.calendarService.isHoliday(taskDate.date))
  );

  public readonly canSetActualTime$: Observable<boolean> = this.taskDate$.pipe(
    switchMap((taskDate: TaskDateModel) => this.taskDetailDatesChangePermissionsService.canSetActualTime(taskDate)),
    shareReplay(1)
  );

  public readonly canChangeStatus$: Observable<boolean> = this.taskDate$.pipe(
    switchMap((taskDate: TaskDateModel) => this.taskDetailDatesChangePermissionsService.canChangeStatus(taskDate)),
    shareReplay(1)
  );

  private readonly subscription: Subscription = new Subscription();

  constructor(
    @Host() private readonly taskDatesComponent: TaskDatesComponent,
    private readonly store: Store,
    private readonly calendarService: CalendarService,
    private readonly taskDetailDatesChangePermissionsService: TaskDetailDatesChangePermissionsService,
    private readonly userTasksRequestsService: UserTasksRequestsService,
    private readonly modalsService: ModalsService
  ) {
    this.subscription.add(this.handleTimeSelectorValueChanges());
  }

  public ngAfterViewChecked(): void {
    this.initDroppable();
  }

  public ngOnDestroy(): void {
    this.subscription.unsubscribe();
  }

  public openCommentsModal(): void {
    this.taskDate$
      .pipe(
        take(1),
        withLatestFrom(this.taskDetail$),
        filter(([_, taskDetail]: [TaskDateModel, TaskDetailModel]) => !isNullOrUndefined(taskDetail.performer))
      )
      .subscribe(([taskDate, taskDetail]: [TaskDateModel, TaskDetailModel]) => {
        this.modalsService.open<TaskDateCommentsModalComponent, TaskDateCommentsModalData, null>(
          TaskDateCommentsModalComponent,
          {
            hasBackdrop: true,
            closeOnBackdropClick: true,
            data: { userTaskId: taskDetail.performer.userTaskId, taskId: taskDetail.taskId, date: taskDate.date }
          }
        );
      });
  }

  private getDefaultTaskDate(daysOffset: number): TaskDateModel {
    return {
      date: dateClearTime(addDays(new Date(), daysOffset)),
      plannedMinutes: 0,
      actualMinutes: 0,
      status: AcceptStatus.New,
      commentsCount: 0
    };
  }

  private handleTimeSelectorValueChanges(): Subscription {
    return this.timeSelectorControl.valueChanges
      .pipe(distinctUntilChanged(), withLatestFrom(this.taskDate$, this.taskDetail$))
      .subscribe(([actualMinutes, taskDate, taskDetail]: [number, TaskDateModel, TaskDetailModel]) => {
        const data: ActualTimeMultipleModel = {
          userId: taskDetail.performer.userId,
          taskId: taskDetail.taskId,
          userTaskId: taskDetail.performer.userTaskId,
          minutes: actualMinutes,
          days: [taskDate.date]
        };
        this.store.dispatch(new TaskDetailDatesActions.SetActualTime(data));
        this.dropapble.close();
      });
  }

  private initDroppable(): void {
    if (isNullOrUndefined(this.dropapble) || this.droppableInited) {
      return;
    }
    this.dropapble.beforeOpen = this.beforeDroppableOpen;
    this.droppableInited = true;
  }

  private readonly beforeDroppableOpen = () => {
    return this.store.select(CurrentUserState.userId()).pipe(
      take(1),
      withLatestFrom(this.taskDate$),
      switchMap(([currentUserId, taskDate]: [string, TaskDateModel]) =>
        this.userTasksRequestsService.getAvailableActualTime(currentUserId, taskDate.date)
      ),
      withLatestFrom(this.taskDate$),
      tap(([availableActualTime, taskDate]: [number, TaskDateModel]) => {
        this.timeSelectorControl.setValue(taskDate.actualMinutes, { emitEvent: false });
        this.timeSelectorMaxMinutes$.next(availableActualTime);
      }),
      mapToVoid()
    );
  };
}
