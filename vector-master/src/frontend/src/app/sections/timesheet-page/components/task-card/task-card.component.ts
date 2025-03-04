import { animate, state, style, transition, trigger } from '@angular/animations';
import { AsyncPipe, DOCUMENT } from '@angular/common';
import {
  AfterViewChecked,
  ChangeDetectionStrategy,
  Component,
  ElementRef,
  HostListener,
  Inject,
  Input,
  OnDestroy,
  Renderer2,
  ViewChild,
  ViewEncapsulation
} from '@angular/core';
import { FormControl } from '@angular/forms';
import { VOID } from '@app/constants';
import {
  AcceptStatus,
  ActualTimeMultipleModel,
  CurrentDraggableTaskCard,
  EventUnlistener,
  PermissionName,
  PermissionType,
  TaskCardModel,
  TaskDetailDatesFilterData,
  TaskDetailDrawerData,
  TaskDetailTab,
  TaskStatus
} from '@app/declarations';
import { FlippedCardData } from '@app/declarations/interfaces/flipped-card-data.interface';
import { TaskDetailComponent } from '@app/drawers/task-detail';
import { DrawersService } from '@app/features/drawer/services/drawers.service';
import {
  dateClearTime,
  distinctUntilSerializedChanged,
  filterFalsy,
  filterTruthy,
  getPermissionString,
  isNullOrUndefined,
  mapToVoid
} from '@app/functions';
import { UserTasksRequestsService } from '@app/services';
import { CurrentUserState, TaskCardsActions } from '@app/stores';
import { DroppableComponent } from '@meistersoft/pupakit';
import { Store } from '@ngxs/store';
import { addDays } from 'date-fns';
import { BehaviorSubject, combineLatest, Observable, of, Subscription } from 'rxjs';
import { debounceTime, delay, filter, map, shareReplay, skip, switchMap, take, tap } from 'rxjs/operators';

import { TimesheetCardFlippingService } from '../../services/timesheet-card-flipping.service';
import { TimesheetDragNDropService } from '../../services/timesheet-drag-n-drop.service';

const DRAGGABLE_TASK_STATUES: TaskStatus[] = [
  TaskStatus.New,
  TaskStatus.InProgress,
  TaskStatus.Paused,
  TaskStatus.Decline,
  TaskStatus.Done
];

@Component({
  selector: 'app-task-card',
  templateUrl: './task-card.component.html',
  styleUrls: ['./task-card.component.scss'],
  animations: [
    trigger('flip', [
      state(
        'true',
        style({
          transform: 'rotateY(-180deg)'
        })
      ),
      state(
        'false',
        style({
          transform: 'rotateY(0)'
        })
      ),
      transition('true <=> false', animate('500ms linear'))
    ])
  ],
  encapsulation: ViewEncapsulation.Emulated,
  changeDetection: ChangeDetectionStrategy.OnPush,
  providers: [AsyncPipe]
})
export class TaskCardComponent implements AfterViewChecked, OnDestroy {
  @Input() public task: TaskCardModel;

  @ViewChild(DroppableComponent) public droppable: DroppableComponent;

  public readonly isCardFlipped$: BehaviorSubject<boolean> = new BehaviorSubject(false);

  public readonly selectedDate$: BehaviorSubject<Date> = new BehaviorSubject(dateClearTime(new Date()));

  public readonly isLoading$: BehaviorSubject<boolean> = new BehaviorSubject(false);

  public readonly isDragging$: Observable<boolean> = this.timesheetDragNDropService.currentDraggableTaskCard$.pipe(
    map(
      (currentDraggableListItem: CurrentDraggableTaskCard) =>
        currentDraggableListItem?.task.userTaskId === this.task.userTaskId
    )
  );

  public readonly isAvailableTaskStatusColumn$: Observable<
    boolean
  > = this.timesheetDragNDropService.availableTaskStatuses$.pipe(
    map((availableTaskStatuses: TaskStatus[]) => availableTaskStatuses.includes(this.task.status))
  );

  public readonly lastUsedUserTaskId$: Observable<string> = this.timesheetDragNDropService.lastUsedUserTaskId$;
  public readonly timeSelectorIsOpened$: BehaviorSubject<boolean> = new BehaviorSubject(false);
  public readonly timeControl: FormControl = new FormControl();
  public readonly maxSelectorMinutes$: BehaviorSubject<number> = new BehaviorSubject(0);

  public readonly isCanSubmitTime$: Observable<boolean> = this.selectedDate$.pipe(
    map((selectedDate: Date) => {
      const taskNotNew: boolean = this.task.status !== 'New';
      const selectedDateIsNotAfterToday: boolean = selectedDate <= dateClearTime(new Date());
      return taskNotNew && selectedDateIsNotAfterToday;
    })
  );

  public readonly taskDetailTab: typeof TaskDetailTab = TaskDetailTab;
  public readonly defaultDeclinedDatesFilterState: TaskDetailDatesFilterData = {
    status: AcceptStatus.Declined,
    actualTime: null
  };

  private mouseMoveUnlistener: EventUnlistener;
  private mouseUpUnlistener: EventUnlistener;

  private readonly subscription: Subscription = new Subscription();
  private droppableInited: boolean = false;
  private delayInited: boolean = false;

  public readonly flipTrigger$: Observable<boolean> = this.timesheetCardFlippingService.flippedCardData$.pipe(
    filter(() => !isNullOrUndefined(this.task)),
    map((cardsData: Map<string, FlippedCardData>) => !isNullOrUndefined(cardsData.get(this.task.userTaskId)))
  );

  public readonly flippedCardData$: Observable<
    FlippedCardData
  > = this.timesheetCardFlippingService.flippedCardData$.pipe(
    filter(() => !isNullOrUndefined(this.task)),
    map((cardsData: Map<string, FlippedCardData>) => cardsData.get(this.task.userTaskId)),
    distinctUntilSerializedChanged(),
    tap((flippedCardData: FlippedCardData) => {
      if (!isNullOrUndefined(flippedCardData)) {
        this.selectedDate$.next(flippedCardData.selectedDate);
      }
      this.timeControl.setValue(flippedCardData?.actualMinutes, { emitEvent: false });
    }),
    switchMap((flippedCardData: FlippedCardData) => {
      if (this.delayInited) {
        return of(flippedCardData).pipe(delay(250));
      }
      this.delayInited = true;
      return of(flippedCardData);
    }),
    tap(() => this.isLoading$.next(false)),
    shareReplay(1)
  );

  public readonly isFlipped$: Observable<boolean> = this.flippedCardData$.pipe(
    map((flippedCardData: FlippedCardData) => !isNullOrUndefined(flippedCardData)),
    shareReplay(1)
  );

  public get timeIndicatorPercentage(): number {
    const percentage: number = (this.task.totalActualMinutes * 100) / this.task.totalPlannedMinutes;
    return percentage > 100 ? 100 : percentage;
  }

  constructor(
    private readonly drawersService: DrawersService,
    private readonly renderer: Renderer2,
    @Inject(DOCUMENT) private readonly document: Document,
    private readonly timesheetDragNDropService: TimesheetDragNDropService,
    private readonly timesheetCardFlippingService: TimesheetCardFlippingService,
    private readonly userTasksRequestsService: UserTasksRequestsService,
    private readonly store: Store,
    public readonly taskCardRef: ElementRef<HTMLElement>
  ) {
    this.subscription.add(this.handleTimeControlValueChanges()).add(this.handleSelectedDateChanges());
  }

  public ngAfterViewChecked(): void {
    this.initDroppable();
  }

  public ngOnDestroy(): void {
    this.subscription.unsubscribe();
  }

  public cardClickHandler(): void {
    this.flipTrigger$
      .pipe(take(1))
      .pipe(
        filterFalsy(),
        switchMap(() =>
          this.store.selectOnce(
            CurrentUserState.hasTargetPermission(getPermissionString(PermissionName.Tasks, PermissionType.Read))
          )
        ),
        filterTruthy()
      )
      .subscribe(() => {
        this.timesheetDragNDropService.lastUsedUserTaskId$.next(this.task.userTaskId);
        this.openTaskDetails();
      });
  }

  public toggleFlip(): void {
    this.flipTrigger$.pipe(take(1)).subscribe((isFlipped: boolean) => {
      this.timesheetCardFlippingService.flipCard(this.task.userTaskId, !isFlipped);
    });
  }

  public previousDay(): void {
    this.selectedDate$.pipe(take(1)).subscribe((currentDate: Date) => {
      const previousDay: Date = addDays(currentDate, -1);
      this.selectedDate$.next(previousDay);
    });
  }

  public nextDay(): void {
    this.selectedDate$.pipe(take(1)).subscribe((currentDate: Date) => {
      const nextDay: Date = addDays(currentDate, 1);
      this.selectedDate$.next(nextDay);
    });
  }

  @HostListener('mousedown', ['$event'])
  public mouseDownHandler(event: Event): void {
    this.flipTrigger$
      .pipe(take(1))
      .pipe(
        filterFalsy(),
        switchMap(() =>
          this.store.selectOnce(
            CurrentUserState.hasTargetPermission(
              getPermissionString(PermissionName.TaskStatus, PermissionType.EditOnlyMine)
            )
          )
        ),
        filterTruthy()
      )
      .subscribe(() => {
        event.stopPropagation();
        if (!DRAGGABLE_TASK_STATUES.includes(this.task.status)) {
          return;
        }
        this.listenMouseEvents();
      });
  }

  public openTaskDetails(tab: TaskDetailTab = null, taskDatesFilterData: TaskDetailDatesFilterData = null): void {
    this.drawersService.open<TaskDetailComponent, TaskDetailDrawerData>(TaskDetailComponent, {
      data: {
        taskId: this.task.id,
        canEdit: false,
        isDetached: this.task.isDetached,
        tab,
        filters: taskDatesFilterData
      },
      float: 'right',
      closeOnBackdropClick: true,
      hasBackdrop: true
    });
  }

  private listenMouseEvents(): void {
    this.mouseMoveUnlistener = this.renderer.listen(this.document, 'mousemove', (mouseMoveEvent: MouseEvent) =>
      this.mouseMoveHandler(mouseMoveEvent)
    );

    this.mouseUpUnlistener = this.renderer.listen(this.document, 'mouseup', (mouseUpEvent: MouseEvent) =>
      this.mouseUpHandler(mouseUpEvent)
    );
  }

  private mouseMoveHandler(event: MouseEvent): void {
    event.stopPropagation();
    this.isDragging$.pipe(take(1)).subscribe((isDragging: boolean) => {
      if (!isDragging && !this.task.isDetached) {
        this.dragStart();
      }
      this.timesheetDragNDropService.clonePosition$.next([event.clientX, event.clientY]);
    });
  }

  private mouseUpHandler(event: Event): void {
    event.stopPropagation();
    TaskCardComponent.unlisten(this.mouseMoveUnlistener);
    TaskCardComponent.unlisten(this.mouseUpUnlistener);
    this.timesheetDragNDropService.drop();
  }

  private dragStart(): void {
    this.timesheetDragNDropService.dragStart({
      task: this.task,
      element: this.taskCardRef.nativeElement
    });
  }

  private initDroppable(): void {
    this.flipTrigger$.pipe(take(1)).subscribe((isFlipped: boolean) => {
      if (!isFlipped || isNullOrUndefined(this.droppable)) {
        this.droppableInited = false;
        return;
      }
      if (this.droppableInited) {
        return;
      }
      this.droppableInited = true;
      this.droppable.beforeOpen = () => this.beforeDroppableOpen();
      this.droppable.beforeClose = () => this.beforeDroppableClose();
    });
  }

  private beforeDroppableOpen(): Observable<void> {
    return combineLatest([this.store.select(CurrentUserState.userId()), this.selectedDate$]).pipe(
      take(1),
      switchMap(([currentUserId, selectedDate]: [string, Date]) =>
        this.userTasksRequestsService.getAvailableActualTime(currentUserId, selectedDate)
      ),
      tap((availableActualMinutes: number) => {
        this.maxSelectorMinutes$.next(availableActualMinutes);
        this.timeSelectorIsOpened$.next(true);
      }),
      mapToVoid()
    );
  }

  private beforeDroppableClose(): Observable<void> {
    this.timeSelectorIsOpened$.next(false);
    return of(VOID);
  }

  private handleTimeControlValueChanges(): Subscription {
    return this.timeControl.valueChanges.subscribe((actualMinutes: number) => {
      this.updateActualTime(actualMinutes);

      this.droppable.close();
    });
  }

  private handleSelectedDateChanges(): Subscription {
    return this.selectedDate$
      .pipe(
        skip(1),
        tap(() => this.isLoading$.next(true)),
        debounceTime(500)
      )
      .subscribe((currentDate: Date) => {
        this.timesheetCardFlippingService.setData(this.task.userTaskId, currentDate);
      });
  }

  private updateActualTime(actualMinutes: number): void {
    combineLatest([this.store.select(CurrentUserState.userId()), this.selectedDate$, this.flippedCardData$])
      .pipe(take(1))
      .subscribe(([currentUserId, selectedDate, flippedCardData]: [string, Date, FlippedCardData]) => {
        const actualTimeForBackend: ActualTimeMultipleModel = {
          userId: currentUserId,
          taskId: this.task.id,
          userTaskId: this.task.userTaskId,
          minutes: actualMinutes,
          days: [selectedDate]
        };

        this.timesheetDragNDropService.lastUsedUserTaskId$.next(this.task.userTaskId);

        const deltaMinutes: number = actualMinutes - flippedCardData.actualMinutes;
        return this.store.dispatch(
          new TaskCardsActions.UpdateTotalActualTimeWithRequest(actualTimeForBackend, deltaMinutes)
        );
      });
  }

  private static unlisten(eventUnlistener: EventUnlistener): void {
    if (!isNullOrUndefined(eventUnlistener)) {
      eventUnlistener();
    }
  }
}
