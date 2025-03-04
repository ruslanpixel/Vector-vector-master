import { ChangeDetectionStrategy, Component, ElementRef, OnInit, ViewChild, ViewEncapsulation } from '@angular/core';
import { VOID } from '@app/constants';
import {
  PermissionName,
  PermissionType,
  PlannedServiceTask,
  PlanningCellData,
  PlanningDayStatusSelectorModalData,
  PlanningLegendUserTaskModel,
  PlanningPageMode,
  PlanningTimeRow,
  PlanningTimeSelectorModalData,
  ServiceTaskModel,
  TaskDateCommentsModalData,
  TaskStatus
} from '@app/declarations';
import { PlanningCalendarCellBase } from '@app/declarations/classes/abstract';
import { ModalsService } from '@app/features/modal/services/modals.service';
import {
  dateClearTime,
  filterTruthy,
  getPermissionString,
  isNullOrUndefined,
  minutesToHoursAndMinutes
} from '@app/functions';
import {
  PlanningDayStatusSelectorModalComponent,
  PlanningTimeSelectorModalComponent,
  TaskDateCommentsModalComponent
} from '@app/modals';
import { PlanningMultiselectionService } from '@app/sections/planning-page/services/planning-multiselection.service';
import { PlanningRowsService } from '@app/sections/planning-page/services/planning-rows.service';
import { PlanningTimeService } from '@app/sections/planning-page/services/planning-time.service';
import { CurrentUserState, ServiceTasksState } from '@app/stores';
import { Store } from '@ngxs/store';
import { addDays, isBefore, isSameDay } from 'date-fns';
import { combineLatest, forkJoin, Observable, of } from 'rxjs';
import { filter, map, switchMap, take } from 'rxjs/operators';

@Component({
  selector: 'app-user-task-calendar-cell',
  templateUrl: './user-task-calendar-cell.component.html',
  styleUrls: ['./user-task-calendar-cell.component.scss'],
  encapsulation: ViewEncapsulation.Emulated,
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class UserTaskCalendarCellComponent extends PlanningCalendarCellBase<PlanningLegendUserTaskModel>
  implements OnInit {
  @ViewChild('cell') public cellRef: ElementRef<HTMLElement>;

  private readonly hasTaskPlannedTimeEditOnlyMyTeamsPermission$: Observable<boolean> = this.store.select(
    CurrentUserState.hasTargetPermission(
      getPermissionString(PermissionName.TaskPlannedTime, PermissionType.EditOnlyMyTeams)
    )
  );
  private readonly hasTaskDateStatusEditOnlyMyTeamsPermission$: Observable<boolean> = this.store.select(
    CurrentUserState.hasTargetPermission(
      getPermissionString(PermissionName.TaskDateStatus, PermissionType.EditOnlyMyTeams)
    )
  );

  public readonly taskStatus: typeof TaskStatus = TaskStatus;

  private readonly serviceTasks$: Observable<ServiceTaskModel[]> = this.store.select(ServiceTasksState);

  public readonly availableTaskStatuses: TaskStatus[] = [TaskStatus.New];

  public isSelected$: Observable<boolean>;

  public isSelectable$: Observable<boolean>;

  constructor(
    protected readonly planningMultiselectionService: PlanningMultiselectionService,
    protected readonly elementRef: ElementRef<HTMLElement>,
    protected readonly planningRowsService: PlanningRowsService,
    protected readonly planningTimeService: PlanningTimeService,
    private readonly store: Store,
    private readonly modalsService: ModalsService
  ) {
    super(planningMultiselectionService, elementRef, planningRowsService, planningTimeService);
  }

  protected select(): void {
    this.isSelectable$
      .pipe(
        take(1),
        filterTruthy(),
        switchMap(() => this.value$.pipe(take(1)))
      )
      .subscribe((value: PlanningCellData) => this.planningMultiselectionService.select(value.date, this.rowId));
  }

  protected selectionCompleteHandler(dates: Date[]): void {
    forkJoin([
      this.value$.pipe(take(1)),
      this.data$.pipe(take(1)),
      this.timeRow$.pipe(take(1)),
      this.mode$.pipe(take(1))
    ])
      .pipe(
        filter(
          ([value]: [PlanningCellData, PlanningLegendUserTaskModel, PlanningTimeRow, PlanningPageMode]) =>
            isSameDay(dates[dates.length - 1], value.date) &&
            this.planningMultiselectionService.currentRowId === this.rowId
        ),
        switchMap(
          ([value, data, timeRow, mode]: [
            PlanningCellData,
            PlanningLegendUserTaskModel,
            PlanningTimeRow,
            PlanningPageMode
          ]) => {
            switch (mode) {
              case PlanningPageMode.Plan:
                return this.openTimeSelector(value, data, timeRow, dates);
              case PlanningPageMode.Fact:
              default:
                return this.openDayStatusSelector(value, data, timeRow, dates);
            }
          }
        )
      )
      .subscribe(() => {
        this.planningMultiselectionService.clearSelected();
      });
  }

  public ngOnInit(): void {
    super.ngOnInit();
    this.isSelected$ = this.value$.pipe(
      switchMap((value: PlanningCellData) => this.planningMultiselectionService.isSelected(this.rowId, value.date))
    );
    this.isSelectable$ = combineLatest([
      this.data$,
      this.value$,
      this.mode$,
      this.hasTaskPlannedTimeEditOnlyMyTeamsPermission$,
      this.hasTaskDateStatusEditOnlyMyTeamsPermission$
    ]).pipe(
      map(
        ([data, value, mode, hasTaskPlannedTimeEditOnlyMyTeamsPermission, hasTaskDateStatusEditOnlyMyTeamsPermission]: [
          PlanningLegendUserTaskModel,
          PlanningCellData,
          PlanningPageMode,
          boolean,
          boolean
        ]) => {
          const hasPermissions: boolean =
            (mode === PlanningPageMode.Plan && hasTaskPlannedTimeEditOnlyMyTeamsPermission) ||
            (mode === PlanningPageMode.Fact && hasTaskDateStatusEditOnlyMyTeamsPermission);

          const now: Date = dateClearTime(new Date());
          const nextDay: Date = addDays(now, 1);
          const factPredicate: boolean = mode === PlanningPageMode.Fact && isBefore(value.date, nextDay);

          const userIdIsNotEmpty: boolean = !isNullOrUndefined(data.userId);
          const taskStatusIsAvailable: boolean = this.availableTaskStatuses.includes(data.userTaskStatus);
          const planPredicate: boolean = mode === PlanningPageMode.Plan && userIdIsNotEmpty && taskStatusIsAvailable;

          return hasPermissions && (factPredicate || planPredicate);
        }
      )
    );
  }

  public getServiceTasksText(cellServiceTasks: PlannedServiceTask[]): Observable<string> {
    return this.serviceTasks$.pipe(
      map((serviceTasks: ServiceTaskModel[]) => {
        return cellServiceTasks
          .reduce((result: string[], cellServiceTask: PlannedServiceTask) => {
            const serviceTaskShortName: string = serviceTasks.find(
              (serviceTask: ServiceTaskModel) => serviceTask.id === cellServiceTask.id
            )?.shortName;
            result.push(`${serviceTaskShortName} - ${minutesToHoursAndMinutes(cellServiceTask.plannedMinutes)}`);
            return result;
          }, [])
          .join(', ');
      })
    );
  }

  public openCommentsModal(event: MouseEvent): void {
    event.stopPropagation();

    forkJoin([this.data$.pipe(take(1)), this.value$.pipe(take(1))]).subscribe(
      ([data, value]: [PlanningLegendUserTaskModel, PlanningCellData]) => {
        this.modalsService.open<TaskDateCommentsModalComponent, TaskDateCommentsModalData, null>(
          TaskDateCommentsModalComponent,
          {
            hasBackdrop: true,
            closeOnBackdropClick: true,
            data: {
              userTaskId: data.userTaskId,
              taskId: data.taskId,
              date: dateClearTime(value.date)
            }
          }
        );
      }
    );
  }

  private openTimeSelector(
    value: PlanningCellData,
    data: PlanningLegendUserTaskModel,
    timeRow: PlanningTimeRow,
    dates: Date[]
  ): Observable<void> {
    const cellClientRect: ClientRect = this.cellRef.nativeElement.getBoundingClientRect();
    return this.modalsService.open<PlanningTimeSelectorModalComponent, PlanningTimeSelectorModalData, null>(
      PlanningTimeSelectorModalComponent,
      {
        data: {
          cellData: value,
          rowData: data,
          timeRow,
          selectedDates: dates
        },
        hasBackdrop: true,
        closeOnBackdropClick: true,
        position: [cellClientRect.left, cellClientRect.top],
        isBackdropTransparent: true,
        viewportMarginPx: 10
      }
    );
  }

  private openDayStatusSelector(
    value: PlanningCellData,
    data: PlanningLegendUserTaskModel,
    timeRow: PlanningTimeRow,
    dates: Date[]
  ): Observable<void> {
    if (isNullOrUndefined(this.cellRef)) {
      return of(VOID);
    }

    const cellClientRect: ClientRect = this.cellRef.nativeElement.getBoundingClientRect();
    return this.modalsService.open<PlanningDayStatusSelectorModalComponent, PlanningDayStatusSelectorModalData, null>(
      PlanningDayStatusSelectorModalComponent,
      {
        data: {
          cellData: value,
          rowData: data,
          timeRow,
          selectedDates: dates
        },
        hasBackdrop: true,
        closeOnBackdropClick: true,
        position: [cellClientRect.left + cellClientRect.width, cellClientRect.top],
        isBackdropTransparent: true,
        viewportMarginPx: 10
      }
    );
  }
}
