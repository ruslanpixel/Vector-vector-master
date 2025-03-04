import { ListRange } from '@angular/cdk/collections';
import { CdkVirtualScrollViewport } from '@angular/cdk/scrolling';
import { AsyncPipe } from '@angular/common';
import {
  AfterViewInit,
  ChangeDetectionStrategy,
  Component,
  ElementRef,
  Input,
  OnDestroy,
  TrackByFunction,
  ViewChild,
  ViewEncapsulation
} from '@angular/core';
import { FormControl, FormGroup } from '@angular/forms';
import {
  AcceptStatus,
  ActualTimeStatus,
  TaskDateWithDaysOffset,
  TaskDetailDatesFilterData,
  TaskDetailModel,
  TaskPerformerModel
} from '@app/declarations';
import { distinctUntilSerializedChanged, filterNotNil, isNonEmptyArray, isNullOrUndefined } from '@app/functions';
import { UserAsyncPipe } from '@app/shared/pipes';
import { TaskDetailDatesActions, TaskDetailDatesState, TaskDetailState } from '@app/stores';
import { DropdownItem } from '@meistersoft/pupakit';
import { Store } from '@ngxs/store';
import { BehaviorSubject, combineLatest, Observable, ReplaySubject, Subscription } from 'rxjs';
import { filter, map, shareReplay, skip, startWith, switchMap, take, tap, withLatestFrom } from 'rxjs/operators';

import { TaskDetailDatesChangePermissionsService, TaskDetailDatesMultiselectionService } from '../../services';

const TOP_MULTISELECTION_BLIND_SPOT_PX: number = 140;

@Component({
  selector: 'app-task-dates',
  templateUrl: './task-dates.component.html',
  styleUrls: ['./task-dates.component.scss'],
  encapsulation: ViewEncapsulation.Emulated,
  changeDetection: ChangeDetectionStrategy.OnPush,
  providers: [TaskDetailDatesMultiselectionService, TaskDetailDatesChangePermissionsService, UserAsyncPipe, AsyncPipe]
})
export class TaskDatesComponent implements AfterViewInit, OnDestroy {
  @ViewChild('virtualScrollViewport') public virtualScrollViewport: CdkVirtualScrollViewport;

  @Input() public filters: TaskDetailDatesFilterData;

  public readonly filterStatusItems: DropdownItem<AcceptStatus>[] = [
    { caption: 'Все', data: null },
    { caption: 'Не определено', data: AcceptStatus.New },
    { caption: 'Принято', data: AcceptStatus.Accepted },
    { caption: 'Отклонено', data: AcceptStatus.Declined }
  ];

  public readonly filterActualTimeItems: DropdownItem<ActualTimeStatus>[] = [
    { caption: 'Все', data: null },
    { caption: 'Со списаниями', data: ActualTimeStatus.HasActualMinutes },
    { caption: 'Без списаний', data: ActualTimeStatus.HasNotActualMinutes }
  ];

  public readonly filterForm: FormGroup = new FormGroup({
    status: new FormControl(),
    actualTime: new FormControl()
  });

  public readonly taskPerformersUserTaskId: FormControl = new FormControl(null);

  public readonly detachedPerformerItems$: BehaviorSubject<DropdownItem<string>[]> = new BehaviorSubject([]);

  public get virtualScrollViewportElement(): HTMLElement {
    return this.virtualScrollViewport.elementRef.nativeElement;
  }

  public readonly itemHeightPx: number = 65;
  public readonly isLoading$: BehaviorSubject<boolean> = new BehaviorSubject(true);

  private readonly task$: Observable<TaskDetailModel> = this.store.select(TaskDetailState);
  public readonly taskDates$: Observable<TaskDateWithDaysOffset[]> = this.store
    .select(TaskDetailDatesState.getWithDaysOffset())
    .pipe(
      filterNotNil(),
      tap(() => this.isLoading$.next(false)),
      shareReplay(1)
    );

  public validDaysOffsetList$: Observable<number[]> = combineLatest([
    this.taskDates$,
    this.filterForm.valueChanges.pipe(startWith({ status: null, actualTime: null }))
  ]).pipe(
    map(([taskDates, filterValues]: [TaskDateWithDaysOffset[], TaskDetailDatesFilterData]) =>
      TaskDatesComponent.getValidDaysOffsetList(taskDates, filterValues)
    ),
    shareReplay(1)
  );

  private readonly listRange$: ReplaySubject<ListRange> = new ReplaySubject(1);

  public readonly daysOffsetList$: Observable<number[]> = combineLatest([
    this.validDaysOffsetList$,
    this.listRange$
  ]).pipe(
    map(([validDaysOffsetList, listRange]: [number[], ListRange]) =>
      TaskDatesComponent.getDaysOffsetList(validDaysOffsetList, listRange)
    ),
    tap((daysOffsetList: number[]) => this.taskDetailDatesMultiselectionService.daysOffsetList$.next(daysOffsetList)),
    shareReplay(1)
  );

  private viewportItemsCount: number = 0;

  private readonly subscription: Subscription = new Subscription();

  constructor(
    private readonly store: Store,
    private readonly taskDetailDatesMultiselectionService: TaskDetailDatesMultiselectionService,
    private readonly taskDetailDatesChangePermissionsService: TaskDetailDatesChangePermissionsService,
    private readonly userAsyncPipe: UserAsyncPipe,
    private readonly elementRef: ElementRef<HTMLElement>
  ) {}

  public readonly trackByDaysOffset: TrackByFunction<number> = (_: number, daysOffset: number) => daysOffset;

  public ngAfterViewInit(): void {
    const viewportHeightPx: number = this.virtualScrollViewportElement.getBoundingClientRect().height;
    this.viewportItemsCount = Math.ceil(viewportHeightPx / this.itemHeightPx);

    this.generateInitialListRange();
    this.initialScrollToToday();

    this.setDetachedPerformerItems();

    this.subscription
      .add(this.handleVirtualScrollViewportElementScrolled())
      .add(this.validDaysOffsetListChanges())
      .add(this.onPerformerChange());

    if (!isNullOrUndefined(this.filters)) {
      this.filterForm.setValue(this.filters);
    }

    this.taskDetailDatesMultiselectionService.listenContainer(this.elementRef.nativeElement, {
      top: TOP_MULTISELECTION_BLIND_SPOT_PX,
      right: 0,
      bottom: 0,
      left: 0
    });
  }

  public ngOnDestroy(): void {
    this.subscription.unsubscribe();
    this.store.dispatch(new TaskDetailDatesActions.Clear());
  }

  private generateInitialListRange(): void {
    const halfViewportItemsCount: number = Math.round(this.viewportItemsCount / 2);
    this.listRange$.next({
      start: -halfViewportItemsCount,
      end: halfViewportItemsCount
    });
  }

  private initialScrollToToday(): void {
    this.daysOffsetList$
      .pipe(
        take(1),
        switchMap(() => this.listRange$.pipe(take(1)))
      )
      .subscribe((listRange: ListRange) => this.scrollToToday(listRange));
  }

  private scrollToToday(listRange: ListRange): void {
    requestAnimationFrame(() => {
      const halfViewportItemsCount: number = Math.floor(this.viewportItemsCount / 2);
      const scrollOffset: number = (Math.abs(listRange.start) - halfViewportItemsCount) * this.itemHeightPx;
      this.virtualScrollViewport.scrollToOffset(scrollOffset > 0 ? scrollOffset : this.itemHeightPx);
    });
  }

  private handleVirtualScrollViewportElementScrolled(): Subscription {
    return this.virtualScrollViewport
      .elementScrolled()
      .pipe(
        map(() => this.virtualScrollViewportElement),
        withLatestFrom(this.listRange$, this.validDaysOffsetList$)
      )
      .subscribe(([target, listRange, validDaysOffsetList]: [HTMLElement, ListRange, number[]]) => {
        if (!isNullOrUndefined(validDaysOffsetList)) {
          return;
        }

        const isTopEndOfViewport: boolean = target.scrollTop === 0;
        const isBottomEndOfViewport: boolean = target.offsetHeight + target.scrollTop >= target.scrollHeight;

        if (isTopEndOfViewport) {
          this.addTopDaysOffsetAndScroll(listRange);
          return;
        }
        if (isBottomEndOfViewport) {
          this.addBottomDaysOffset(listRange);
          return;
        }
      });
  }

  private validDaysOffsetListChanges(): Subscription {
    return this.validDaysOffsetList$
      .pipe(
        distinctUntilSerializedChanged(),
        filter((validDaysOffsetList: number[]) => validDaysOffsetList === null),
        skip(1),
        switchMap(() => this.listRange$)
      )
      .subscribe((listRange: ListRange) => this.scrollToToday(listRange));
  }

  private addTopDaysOffsetAndScroll(listRange: ListRange): void {
    this.listRange$.next({
      start: listRange.start - this.viewportItemsCount,
      end: listRange.end
    });
    requestAnimationFrame(() => {
      const scrollOffset: number = this.viewportItemsCount * this.itemHeightPx;
      this.virtualScrollViewport.scrollToOffset(scrollOffset);
    });
  }

  private addBottomDaysOffset(listRange: ListRange): void {
    this.listRange$.next({
      start: listRange.start,
      end: listRange.end + this.viewportItemsCount
    });
  }

  private setDetachedPerformerItems(): void {
    this.task$.pipe(take(1)).subscribe((task: TaskDetailModel) => {
      const detachedPerformerItems: DropdownItem<string>[] = [];
      if (!isNullOrUndefined(task.performer)) {
        const currentPerformerItem: DropdownItem<string> = this.generateDetachedPerformerItems(task.performer);
        detachedPerformerItems.push(currentPerformerItem);
      }
      if (isNonEmptyArray(task.detachedPerformers)) {
        for (const detachPerformer of task.detachedPerformers) {
          const detachPerformerItem: DropdownItem<string> = this.generateDetachedPerformerItems(detachPerformer);
          detachedPerformerItems.push(detachPerformerItem);
        }
      }
      this.detachedPerformerItems$.next(detachedPerformerItems);
    });
  }

  private generateDetachedPerformerItems(performer: TaskPerformerModel): DropdownItem<string> {
    return { caption: this.userAsyncPipe.transform(performer.userId), data: performer.userTaskId };
  }

  private onPerformerChange(): Subscription {
    return this.taskPerformersUserTaskId.valueChanges
      .pipe(withLatestFrom(this.task$.pipe(take(1))))
      .subscribe(([userTaskId, task]: [string, TaskDetailModel]) => {
        this.store.dispatch(new TaskDetailDatesActions.Get(task.taskId, userTaskId));
        this.taskDetailDatesChangePermissionsService.selectedUserTaskId$.next(userTaskId);
      });
  }

  private static getValidDaysOffsetList(
    taskDates: TaskDateWithDaysOffset[],
    filterValues: TaskDetailDatesFilterData
  ): number[] {
    if (isNullOrUndefined(filterValues.status) && isNullOrUndefined(filterValues.actualTime)) {
      return null;
    }

    return taskDates.reduce((validDaysOffetList: number[], taskDate: TaskDateWithDaysOffset) => {
      if (
        taskDate.status === AcceptStatus.New &&
        Object.is(taskDate.actualMinutes, 0) &&
        Object.is(taskDate.plannedMinutes, 0) &&
        Object.is(taskDate.commentsCount, 0)
      ) {
        return validDaysOffetList;
      }

      const statusSatisfiesTheFilter: boolean =
        isNullOrUndefined(filterValues.status) || taskDate.status === filterValues.status;

      const actualTimeSatisfiesTheFilter: boolean =
        isNullOrUndefined(filterValues.actualTime) ||
        (filterValues.actualTime === ActualTimeStatus.HasActualMinutes
          ? taskDate.actualMinutes > 0
          : taskDate.actualMinutes === 0);

      if (statusSatisfiesTheFilter && actualTimeSatisfiesTheFilter) {
        validDaysOffetList.push(taskDate.daysOffset);
      }
      return validDaysOffetList;
    }, []);
  }

  private static getDaysOffsetList(validDaysOffsetList: number[], listRange: ListRange): number[] {
    const immutableListRange: ListRange = { ...listRange };

    if (!isNullOrUndefined(validDaysOffsetList)) {
      const minDaysOffset: number = validDaysOffsetList.reduce(
        (min: number, daysOffset: number) => (daysOffset < min ? daysOffset : min),
        0
      );
      const maxDaysOffset: number = validDaysOffsetList.reduce(
        (max: number, daysOffset: number) => (daysOffset > max ? daysOffset : max),
        0
      );
      immutableListRange.start = minDaysOffset;
      immutableListRange.end = maxDaysOffset;
    }

    const generatedDaysOffsetList: number[] = [];
    for (let i: number = immutableListRange.start; i <= immutableListRange.end; i++) {
      if (!isNullOrUndefined(validDaysOffsetList) && !validDaysOffsetList.includes(i)) {
        continue;
      }
      generatedDaysOffsetList.push(i);
    }
    return generatedDaysOffsetList;
  }
}
