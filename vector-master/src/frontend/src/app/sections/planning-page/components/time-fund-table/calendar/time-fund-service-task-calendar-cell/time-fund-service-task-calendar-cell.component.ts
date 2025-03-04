import {
  AfterViewInit,
  ChangeDetectionStrategy,
  Component,
  ElementRef,
  OnDestroy,
  OnInit,
  ViewChild,
  ViewEncapsulation
} from '@angular/core';
import { FormControl } from '@angular/forms';
import { VOID } from '@app/constants';
import {
  CalendarHeaderCell,
  DateKeyValueModel,
  PermissionName,
  PermissionType,
  PlannedDeltaTime,
  PlanningSelectedCell,
  PlanningSelectedDate,
  PlanningServiceTaskDateModel,
  PlanningServiceTaskModel,
  PlanningTimeFundRowData
} from '@app/declarations';
import { PlanningTimeFundCalendarCellBase } from '@app/declarations/classes/abstract';
import { filterNotNil, filterTruthy, getPermissionString, mapToVoid } from '@app/functions';
import { PlanningServiceTasksMultiselectionService } from '@app/sections/planning-page/services/planning-service-tasks-multiselection.service';
import { PlanningTimeFundRowsService } from '@app/sections/planning-page/services/planning-time-fund-rows.service';
import { CalendarService, ServiceTasksRequestsService, TimeSheetHeaderService } from '@app/services';
import { CurrentUserState, PlanningTimeFundActions } from '@app/stores';
import { DroppableComponent } from '@meistersoft/pupakit';
import { Store } from '@ngxs/store';
import { BehaviorSubject, forkJoin, Observable, of, Subscription } from 'rxjs';
import { filter, switchMap, take, tap, withLatestFrom } from 'rxjs/operators';

@Component({
  selector: 'app-time-fund-service-task-calendar-cell',
  templateUrl: './time-fund-service-task-calendar-cell.component.html',
  styleUrls: ['./time-fund-service-task-calendar-cell.component.scss'],
  encapsulation: ViewEncapsulation.Emulated,
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class TimeFundServiceTaskCalendarCellComponent
  extends PlanningTimeFundCalendarCellBase<PlanningServiceTaskDateModel, PlanningServiceTaskModel>
  implements OnInit, AfterViewInit, OnDestroy {
  @ViewChild(DroppableComponent) public droppable: DroppableComponent;
  @ViewChild('cell') public cellRef: ElementRef<HTMLElement>;

  public readonly timeSelectorIsOpened$: BehaviorSubject<boolean> = new BehaviorSubject(false);
  public readonly timeControl: FormControl = new FormControl();
  public readonly maxSelectorMinutes$: BehaviorSubject<number> = new BehaviorSubject(0);

  public isSelected$: Observable<boolean>;

  private readonly subscription: Subscription = new Subscription();

  constructor(
    private readonly store: Store,
    private readonly planningServiceTasksMultiselectionService: PlanningServiceTasksMultiselectionService,
    private readonly timesheetHeaderService: TimeSheetHeaderService,
    private readonly serviceTasksRequestsService: ServiceTasksRequestsService,
    protected readonly planningTimeFundRowsService: PlanningTimeFundRowsService,
    protected readonly calendarService: CalendarService
  ) {
    super(planningTimeFundRowsService, calendarService);
  }

  public ngOnInit(): void {
    super.ngOnInit();
    this.isSelected$ = this.planningServiceTasksMultiselectionService.isCellSelected(this.rowId, this.columnIndex);
  }

  public ngAfterViewInit(): void {
    this.droppable.beforeOpen = () => this.beforeDroppableOpen();
    this.droppable.beforeClose = () => this.beforeDroppableClose();

    this.subscription
      .add(this.timeControlValueChangesHandler())
      .add(this.handleMultiselectionMousePositionChanges())
      .add(this.onCellsSelectedHandler());
  }

  public ngOnDestroy(): void {
    this.subscription.unsubscribe();
  }

  public cellClickHandler(event: MouseEvent): void {
    event.preventDefault();
    event.stopPropagation();
  }

  private beforeDroppableOpen(): Observable<void> {
    this.timeSelectorIsOpened$.next(true);
    return this.row$.pipe(
      take(1),
      withLatestFrom(
        this.planningServiceTasksMultiselectionService.selectedDates$,
        this.timesheetHeaderService.calendarHeaderCells
      ),
      switchMap(
        (row: [PlanningTimeFundRowData<PlanningServiceTaskModel>, PlanningSelectedDate[], CalendarHeaderCell[]]) =>
          this.getAvailablePlannedTimeAndCellsMinutes(row)
      ),
      withLatestFrom(this.value$),
      tap(
        ([[availablePlannedDateTimes, minutes], value]: [
          [DateKeyValueModel[], number[]],
          PlanningServiceTaskDateModel
        ]) => this.setTimeSelectorParams(availablePlannedDateTimes, minutes, value)
      ),
      mapToVoid()
    );
  }

  private beforeDroppableClose(): Observable<void> {
    this.planningServiceTasksMultiselectionService.isTimeSelectorOpened = false;
    this.planningServiceTasksMultiselectionService.clearSelection();
    this.timeSelectorIsOpened$.next(false);
    return of(VOID);
  }

  private timeControlValueChangesHandler(): Subscription {
    return this.timeControl.valueChanges
      .pipe(withLatestFrom(this.row$, this.planningServiceTasksMultiselectionService.selectedDates$))
      .subscribe(
        ([minutes, row, selectedDates]: [
          number,
          PlanningTimeFundRowData<PlanningServiceTaskModel>,
          PlanningSelectedDate[]
        ]) => {
          this.droppable.close();
          const dates: Date[] = selectedDates.map((selectedDate: PlanningSelectedDate) => selectedDate.date);
          const deltaMinutes: PlannedDeltaTime[] = selectedDates.map((selectedDate: PlanningSelectedDate) => ({
            date: selectedDate.date,
            minutes: selectedDate.minutes - minutes
          }));

          this.store.dispatch(
            new PlanningTimeFundActions.SetServiceTaskPlannedMinutes({
              userId: row.parent.data.userId,
              serviceTaskId: row.data.serviceTaskId,
              minutes,
              dates,
              deltaMinutes
            })
          );
        }
      );
  }

  private handleMultiselectionMousePositionChanges(): Subscription {
    return this.planningServiceTasksMultiselectionService.multiselectorMousePosition$
      .pipe(
        filter((mousePosition: [number, number]) => this.isPointInsideCell(mousePosition)),
        switchMap(() =>
          this.store.selectOnce(
            CurrentUserState.hasTargetPermission(getPermissionString(PermissionName.TimeFund, PermissionType.Edit))
          )
        ),
        filterTruthy(),
        switchMap(() => this.isDayOff().pipe(take(1)))
      )
      .subscribe((isDayOff: boolean) => {
        this.planningServiceTasksMultiselectionService.selectCell({
          rowId: this.rowId,
          columnIndex: this.columnIndex,
          isDayOff
        });
      });
  }

  private isPointInsideCell([x, y]: [number, number]): boolean {
    const clientRect: ClientRect = this.cellRef.nativeElement.getBoundingClientRect();
    return (
      clientRect.left < x &&
      clientRect.left + clientRect.width > x &&
      clientRect.top < y &&
      clientRect.top + clientRect.height > y
    );
  }

  private onCellsSelectedHandler(): Subscription {
    return this.planningServiceTasksMultiselectionService.onCellsSelected$
      .pipe(
        filterNotNil(),
        filter(
          (selectedCell: PlanningSelectedCell) =>
            selectedCell.rowId === this.rowId && selectedCell.columnIndex === this.columnIndex
        )
      )
      .subscribe(() => this.droppable.open());
  }

  private getAvailablePlannedTimeAndCellsMinutes([row, selectedDates, calendarHeaderCells]: [
    PlanningTimeFundRowData,
    PlanningSelectedDate[],
    CalendarHeaderCell[]
  ]): Observable<[DateKeyValueModel[], number[]]> {
    let dates: Date[] = selectedDates.map((selectedDate: PlanningSelectedDate) => selectedDate.date);
    if (Object.is(dates.length, 0)) {
      dates = [calendarHeaderCells[this.columnIndex].date];
    }

    const minutes: number[] = selectedDates.map((selectedDate: PlanningSelectedDate) => selectedDate.minutes);

    return forkJoin([
      this.serviceTasksRequestsService.getAvailableTimeForDates(row.parent.data.userId, dates),
      of(minutes)
    ]);
  }

  private setTimeSelectorParams(
    availablePlannedDateTimes: DateKeyValueModel[],
    minutes: number[],
    value: PlanningServiceTaskDateModel
  ): void {
    const minAvailableMinutes: number = availablePlannedDateTimes.reduce(
      (min: number, current: DateKeyValueModel) => (min < current.value ? min : current.value),
      availablePlannedDateTimes[0].value
    );

    this.maxSelectorMinutes$.next(minAvailableMinutes);

    const minSelectedCellValueMinutes: number =
      minutes.length > 0
        ? minutes.reduce((min: number, current: number) => (min < current ? min : current), minutes[0])
        : value.plannedMinutes;

    this.planningServiceTasksMultiselectionService.isTimeSelectorOpened = true;
    this.timeControl.setValue(minSelectedCellValueMinutes, { emitEvent: false });
  }
}
