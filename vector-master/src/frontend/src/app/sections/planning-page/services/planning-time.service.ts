import { Injectable } from '@angular/core';
import {
  AcceptStatus,
  CalendarHeaderCell,
  PlanningCellData,
  PlanningDataItemDateModel,
  PlanningDataItemModel,
  PlanningDataModel,
  PlanningLegendModel,
  PlanningLegendProjectModel,
  PlanningLegendStageMarkModel,
  PlanningLegendStageModel,
  PlanningLegendUserTaskModel,
  PlanningRowType,
  PlanningTimeFundUserWithServiceTasks,
  PlanningTimeRow,
  PlanningUserTaskCellType
} from '@app/declarations';
import { filterNotNil, isNullOrUndefined } from '@app/functions';
import { CalendarService, TimeSheetHeaderService } from '@app/services';
import { PlanningDataState, PlanningLegendState, PlanningTimeFundState } from '@app/stores';
import { Store } from '@ngxs/store';
import { isSameDay } from 'date-fns';
import { combineLatest, forkJoin, Observable, of } from 'rxjs';
import { debounceTime, map, shareReplay, switchMap, take, tap } from 'rxjs/operators';

import { PlanningModifiedTimeService } from './planning-modified-time.service';

/** @todo move changes checks to planning-modified-ti,e.service.ts */
@Injectable()
export class PlanningTimeService {
  private readonly planningLegend$: Observable<PlanningLegendModel> = this.store
    .select(PlanningLegendState)
    .pipe(filterNotNil());
  private readonly planningData$: Observable<PlanningDataModel> = this.store
    .select(PlanningDataState)
    .pipe(filterNotNil());
  private readonly planningUsersTimeFund$: Observable<PlanningTimeFundUserWithServiceTasks[]> = this.store.select(
    PlanningTimeFundState.timeFundWithoutTeams()
  );

  private readonly timeRows$: Observable<PlanningTimeRow[]> = combineLatest([
    this.planningLegend$,
    this.planningData$
  ]).pipe(
    debounceTime(200),
    map(([legend, data]: [PlanningLegendModel, PlanningDataModel]) =>
      legend.projects.reduce((timeRows: Observable<PlanningTimeRow>[], project: PlanningLegendProjectModel) => {
        timeRows.push(...this.buildStageRows(project.stages, data));
        return timeRows;
      }, [])
    ),
    switchMap((rows$: Observable<PlanningTimeRow>[]) => (rows$.length > 0 ? forkJoin(rows$) : of([]))),
    map((rowsTree: PlanningTimeRow[]) => PlanningTimeService.rowsToPlaneRows(rowsTree)),
    tap((rows: PlanningTimeRow[]) => {
      this.planningModifiedTimeService.modifiedTaskId = null;
      this.planningModifiedTimeService.lastTimeRowsState = new Map(
        rows.map((row: PlanningTimeRow) => [row.rowId, row])
      );
    }),
    shareReplay(1)
  );

  public readonly highlightedTimeRows$: Observable<Map<string, PlanningTimeRow>> = combineLatest([
    this.timeRows$,
    this.planningUsersTimeFund$
  ]).pipe(
    map(([timeRows, planningUsersTimeFund]: [PlanningTimeRow[], PlanningTimeFundUserWithServiceTasks[]]) =>
      timeRows.map((timeRow: PlanningTimeRow) => {
        if (timeRow.type !== PlanningRowType.UserTask) {
          return timeRow;
        }
        const userTimeFund: PlanningTimeFundUserWithServiceTasks = planningUsersTimeFund?.find(
          (timeFund: PlanningTimeFundUserWithServiceTasks) => timeFund.userId === timeRow.userId
        );
        const cells: PlanningCellData[] = timeRow.cells.map((cell: PlanningCellData, index: number) => ({
          ...cell,
          type: PlanningTimeService.getCellType(userTimeFund?.dates[index]?.availableWorkingMinutes),
          plannedServiceTasks: Array.isArray(userTimeFund?.dates[index]?.plannedServiceTasks)
            ? userTimeFund?.dates[index]?.plannedServiceTasks
            : []
        }));
        return {
          ...timeRow,
          cells
        };
      })
    ),
    map((rows: PlanningTimeRow[]) => new Map(rows.map((row: PlanningTimeRow) => [row.rowId, row]))),
    shareReplay(1)
  );

  private readonly calendarCellsTemplate$: Observable<
    PlanningCellData[]
  > = this.timesheetHeaderService.calendarHeaderCells.pipe(
    map((calendarHeaderCells: CalendarHeaderCell[]) =>
      calendarHeaderCells.map((calendarHeaderCell: CalendarHeaderCell) => ({
        date: calendarHeaderCell.date,
        plannedMinutes: 0,
        actualMinutes: 0,
        commentsCount: 0,
        status: AcceptStatus.New,
        type: PlanningUserTaskCellType.Free,
        isInTheDuration: false,
        isStartOfTheDuration: false,
        isEndOfTheDuration: false,
        isDayOff: calendarHeaderCell.isDayOff,
        plannedServiceTasks: []
      }))
    ),
    shareReplay(1)
  );

  constructor(
    private readonly store: Store,
    private readonly calendarService: CalendarService,
    private readonly timesheetHeaderService: TimeSheetHeaderService,
    private readonly planningModifiedTimeService: PlanningModifiedTimeService
  ) {}

  private buildStageRows(stages: PlanningLegendStageModel[], data: PlanningDataModel): Observable<PlanningTimeRow>[] {
    return stages.map((stage: PlanningLegendStageModel) => {
      const someStageMarkModified: boolean = stage.stageMarks.some((stageMark: PlanningLegendStageMarkModel) => {
        const someUserTaskModified: boolean = stageMark.userTasks.some((userTask: PlanningLegendUserTaskModel) => {
          const isUserTaskModified: boolean = this.planningModifiedTimeService.modifiedTaskId === userTask.taskId;
          const userTaskRow: PlanningTimeRow = this.planningModifiedTimeService.lastTimeRowsState?.get(userTask.taskId);
          const isUserTaskEmptyRow: boolean = isNullOrUndefined(userTaskRow);
          return isUserTaskModified || isUserTaskEmptyRow;
        });
        const stageMarkRow: PlanningTimeRow = this.planningModifiedTimeService.lastTimeRowsState?.get(
          stageMark.stageMarkId
        );
        const isStageMarkEmptyRow: boolean = isNullOrUndefined(stageMarkRow);
        return someUserTaskModified || isStageMarkEmptyRow;
      });

      const row: PlanningTimeRow = this.planningModifiedTimeService.lastTimeRowsState?.get(stage.stageId);
      const isLastTimeRowsStateEmpty: boolean = isNullOrUndefined(this.planningModifiedTimeService.lastTimeRowsState);
      const isEmptyRow: boolean = isNullOrUndefined(row);
      const recalculate: boolean = isEmptyRow || someStageMarkModified || isLastTimeRowsStateEmpty;
      if (!recalculate) {
        return of(row);
      }
      const children$: Observable<PlanningTimeRow>[] = this.buildStageMarkRows(stage.stageMarks, data);
      const childrenArray$: Observable<PlanningTimeRow[]> = children$.length > 0 ? forkJoin(children$) : of([]);
      return forkJoin([childrenArray$, this.calendarCellsTemplate$.pipe(take(1))]).pipe(
        map(([children, calendarCells]: [PlanningTimeRow[], PlanningCellData[]]) =>
          PlanningTimeService.mergeChildren(stage.stageId, PlanningRowType.Stage, calendarCells, children)
        )
      );
    });
  }

  private buildStageMarkRows(
    stageMarks: PlanningLegendStageMarkModel[],
    data: PlanningDataModel
  ): Observable<PlanningTimeRow>[] {
    return stageMarks.map((stageMark: PlanningLegendStageMarkModel) => {
      const someUserTaskModified: boolean = stageMark.userTasks.some((userTask: PlanningLegendUserTaskModel) => {
        const isUserTaskModified: boolean = this.planningModifiedTimeService.modifiedTaskId === userTask.taskId;
        const userTaskRow: PlanningTimeRow = this.planningModifiedTimeService.lastTimeRowsState?.get(userTask.taskId);
        const isUserTaskEmptyRow: boolean = isNullOrUndefined(userTaskRow);
        return isUserTaskModified || isUserTaskEmptyRow;
      });
      const row: PlanningTimeRow = this.planningModifiedTimeService.lastTimeRowsState?.get(stageMark.stageMarkId);
      const isLastTimeRowsStateEmpty: boolean = isNullOrUndefined(this.planningModifiedTimeService.lastTimeRowsState);
      const isEmptyRow: boolean = isNullOrUndefined(row);
      const recalculate: boolean = isEmptyRow || someUserTaskModified || isLastTimeRowsStateEmpty;
      if (!recalculate) {
        return of(row);
      }
      const children$: Observable<PlanningTimeRow>[] = this.buildUserTaskRows(stageMark.userTasks, data);
      const childrenArray$: Observable<PlanningTimeRow[]> = children$.length > 0 ? forkJoin(children$) : of([]);
      return forkJoin([childrenArray$, this.calendarCellsTemplate$.pipe(take(1))]).pipe(
        map(([children, calendarCells]: [PlanningTimeRow[], PlanningCellData[]]) =>
          PlanningTimeService.mergeChildren(stageMark.stageMarkId, PlanningRowType.StageMark, calendarCells, children)
        )
      );
    });
  }

  private buildUserTaskRows(
    userTasks: PlanningLegendUserTaskModel[],
    data: PlanningDataModel
  ): Observable<PlanningTimeRow>[] {
    return userTasks.map((userTask: PlanningLegendUserTaskModel) => {
      const row: PlanningTimeRow = this.planningModifiedTimeService.lastTimeRowsState?.get(userTask.taskId);
      const isLastTimeRowsStateEmpty: boolean = isNullOrUndefined(this.planningModifiedTimeService.lastTimeRowsState);
      const isEmptyRow: boolean = isNullOrUndefined(row);
      const isModified: boolean = this.planningModifiedTimeService.modifiedTaskId === userTask.taskId;
      const recalculate: boolean = isEmptyRow || isModified || isLastTimeRowsStateEmpty;
      if (!recalculate) {
        return of(row);
      }
      return forkJoin([
        this.calendarService.getWorkingHoursForDuration(userTask.duration).pipe(take(1)),
        this.calendarCellsTemplate$.pipe(take(1))
      ]).pipe(
        map(([maxPlannedHours, calendarCells]: [number, PlanningCellData[]]) => {
          const userTaskDates: PlanningDataItemDateModel[] = PlanningTimeService.getUserTaskDates(
            data,
            userTask.userTaskId
          );

          let totalPlannedMinutes: number = 0;
          let totalActualMinutes: number = 0;

          for (const userTaskDate of userTaskDates) {
            totalPlannedMinutes += userTaskDate.plannedMinutes;
            totalActualMinutes += userTaskDate.actualMinutes;
          }

          const cells: PlanningCellData[] = calendarCells.map((cell: PlanningCellData) => {
            const currentUserTaskDate: PlanningDataItemDateModel = userTaskDates.find(
              (userTaskDate: PlanningDataItemDateModel) => isSameDay(userTaskDate.date, cell.date)
            );

            if (isNullOrUndefined(currentUserTaskDate)) {
              return cell;
            }

            return {
              ...cell,
              plannedMinutes: currentUserTaskDate.plannedMinutes,
              actualMinutes: currentUserTaskDate.actualMinutes,
              status: currentUserTaskDate.status,
              commentsCount: currentUserTaskDate.commentsCount
            };
          });

          return {
            rowId: userTask.taskId,
            userId: userTask.userId,
            type: PlanningRowType.UserTask,
            totalPlannedMinutes,
            maxPlannedMinutes: maxPlannedHours * 60,
            totalActualMinutes,
            maxActualMinutes: 0,
            cells,
            children: []
          };
        })
      );
    });
  }

  private static rowsToPlaneRows(rows: PlanningTimeRow[]): PlanningTimeRow[] {
    const planeRows: PlanningTimeRow[] = [];
    for (const row of rows) {
      planeRows.push(row);
      planeRows.push(...PlanningTimeService.rowsToPlaneRows(row.children));
    }
    return planeRows;
  }

  private static getUserTaskDates(data: PlanningDataModel, userTaskId: string): PlanningDataItemDateModel[] {
    const userTaskDataItem: PlanningDataItemModel = data.items.find(
      (planningDataItem: PlanningDataItemModel) => planningDataItem.userTaskId === userTaskId
    );
    return isNullOrUndefined(userTaskDataItem) ? [] : userTaskDataItem.dates;
  }

  private static mergeChildren(
    id: string,
    type: PlanningRowType,
    targetCells: PlanningCellData[],
    children: PlanningTimeRow[]
  ): PlanningTimeRow {
    const cells: PlanningCellData[] = targetCells.map((cell: PlanningCellData, index: number) => {
      let cellPlannedMinutes: number = 0;
      let cellActualMinutes: number = 0;

      for (const child of children) {
        cellPlannedMinutes += child.cells[index].plannedMinutes;
        cellActualMinutes += child.cells[index].actualMinutes;
      }
      return {
        ...cell,
        plannedMinutes: cellPlannedMinutes,
        actualMinutes: cellActualMinutes
      };
    });

    let totalPlannedMinutes: number = 0;
    let maxPlannedMinutes: number = 0;
    let totalActualMinutes: number = 0;

    for (const child of children) {
      totalPlannedMinutes += child.totalPlannedMinutes;
      maxPlannedMinutes += child.maxPlannedMinutes;
      totalActualMinutes += child.totalActualMinutes;
    }

    return {
      rowId: id,
      type,
      totalPlannedMinutes,
      maxPlannedMinutes,
      totalActualMinutes,
      cells,
      children,
      userId: null
    };
  }

  private static getCellType(availableWorkingMinutes: number): PlanningUserTaskCellType {
    if (availableWorkingMinutes === 0) {
      return PlanningUserTaskCellType.Normal;
    }
    if (availableWorkingMinutes < 0) {
      return PlanningUserTaskCellType.Over;
    }
    return PlanningUserTaskCellType.Free;
  }
}
