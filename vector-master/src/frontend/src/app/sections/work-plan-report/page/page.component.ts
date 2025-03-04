import { CdkOverlayOrigin } from '@angular/cdk/overlay';
import {
  AfterViewInit,
  ChangeDetectionStrategy,
  Component,
  ElementRef,
  OnDestroy,
  Renderer2,
  ViewChild
} from '@angular/core';
import { FormControl } from '@angular/forms';
import { STATUSES_SORTING_MAP } from '@app/constants/statuses-sorting-map.const';
import {
  CalendarHeaderCell,
  Column,
  ColumnOptions,
  Duration,
  PermissionName,
  PermissionType,
  ReportDataModel,
  ReportLegendModel,
  RowDataCellWorkPlanReport,
  RowDataWorkPlanReport,
  SortOrder,
  TaskDetailDrawerData,
  TaskStatus,
  UserShortModel,
  ValuePair
} from '@app/declarations';
import { TaskDetailComponent } from '@app/drawers/task-detail';
import { DrawersService } from '@app/features/drawer/services/drawers.service';
import {
  filterTruthy,
  getFormattedTranslationKey,
  getPermissionString,
  getUserTextRepresentation,
  parseDurationFromBackend,
  setToLocalStorage
} from '@app/functions';
import { getFromLocalStorage } from '@app/functions/get-from-local-storage.function';
import { isNullOrUndefined } from '@app/functions/is-null-or-undefined.function';
import { repeatLastValueWhen } from '@app/functions/rxjs-operators/repeat-last-value-when';
import { requestWrapper } from '@app/functions/rxjs-operators/request-wrapper';
import { durationValidator } from '@app/functions/validators/duration.valudator';
import { CalendarService } from '@app/services/calendar.service';
import { PlanningReportRequestsService } from '@app/services/requests/planning-report-requests.service';
import { SelectedTimePeriodService } from '@app/services/selected-time-period.service';
import { TimeSheetHeaderService } from '@app/services/time-sheet-header.service';
import { FormatTranslationKeyPipe } from '@app/shared/pipes';
import { CurrentUserState, UsersState } from '@app/stores';
import { AuthService } from '@meistersoft/auth-client';
import { TranslatePipe } from '@ngx-translate/core';
import { Store } from '@ngxs/store';
import { differenceInCalendarDays, eachDay } from 'date-fns';
import { get, get as lodashGet, isNil, sortBy } from 'lodash';
import { BehaviorSubject, combineLatest, forkJoin, from, Observable, of, Subject } from 'rxjs';
import {
  debounceTime,
  distinct,
  filter,
  first,
  map,
  mergeAll,
  pluck,
  shareReplay,
  switchMap,
  take,
  takeUntil,
  tap,
  toArray
} from 'rxjs/operators';

import { WorkPlanColumnsService } from '../services/work-plan-columns.service';
import { WorkPlanExcelReportService } from '../services/work-plan-excel-report.service';

const WORK_PLAN_REPORT_COLUMNS_VISIBILITY: string = 'workPlanReportColumnsVisibility';

@Component({
  selector: 'app-page',
  templateUrl: './page.component.html',
  styleUrls: ['./page.component.scss'],
  providers: [
    SelectedTimePeriodService,
    TimeSheetHeaderService,
    CdkOverlayOrigin,
    TranslatePipe,
    FormatTranslationKeyPipe,
    WorkPlanColumnsService,
    WorkPlanExcelReportService
  ],
  changeDetection: ChangeDetectionStrategy.OnPush
})
/** @deprecated @todo rework module! */
export class PageComponent implements AfterViewInit, OnDestroy {
  private readonly unsubscribe$: Subject<void> = new Subject();

  @ViewChild('wrapper', { read: ElementRef })
  private readonly wrapper: ElementRef;

  @ViewChild('dataView', { read: ElementRef })
  private readonly dataView: ElementRef;

  private previousScrollTop: number;

  private readonly refresh$: Subject<void> = new Subject();
  public durationSelector: FormControl = new FormControl();

  public reportStaticLegendData$: Observable<ReportLegendModel[]>;
  public filteredStaticData$: Observable<ReportLegendModel[]>;
  public dynamicReportData$: Observable<RowDataWorkPlanReport[]>;
  public header$: Observable<CalendarHeaderCell[]>;
  public loading$: BehaviorSubject<boolean> = new BehaviorSubject(true);

  public startColumn: Column;
  public endColumn: Column;

  public readonly columnsVisibilityMap: Map<string, boolean> = !isNullOrUndefined(
    this.getColumnsVisibilityFromLocalStorage()
  )
    ? this.getColumnsVisibilityFromLocalStorage()
    : new Map();

  public empty$: Observable<boolean>;

  private readonly users$: Observable<UserShortModel[]> = this.store.select(UsersState);

  private readonly currentUserId: string = this.authService.getUserId();

  public readonly hasTasksReadPermission$: Observable<boolean> = this.store.select(
    CurrentUserState.hasTargetPermission(getPermissionString(PermissionName.Tasks, PermissionType.Read))
  );

  constructor(
    public readonly workPlanExcelReportService: WorkPlanExcelReportService,
    public readonly workPlanColumnsService: WorkPlanColumnsService,
    public readonly selectedTimePeriodService: SelectedTimePeriodService,
    private readonly timeSheetHeaderService: TimeSheetHeaderService,
    private readonly planningReportRequestsService: PlanningReportRequestsService,
    private readonly calendarService: CalendarService,
    private readonly renderer: Renderer2,
    private readonly authService: AuthService,
    private readonly store: Store,
    private readonly drawersService: DrawersService,
    protected readonly translatePipe: TranslatePipe
  ) {
    this.header$ = this.timeSheetHeaderService.calendarHeaderCells;

    this.selectedTimePeriodService.timePeriod$.pipe(first()).subscribe(duration => {
      this.durationSelector.setValue(duration);
    });
    this.durationSelector.setValidators(durationValidator());
    this.durationSelector.valueChanges
      .pipe(
        debounceTime(300),
        filter(() => isNullOrUndefined(this.durationSelector.errors))
      )
      .subscribe((duration: Duration) => {
        this.selectedTimePeriodService.setTimePeriod(duration);
      });

    this.reportStaticLegendData$ = this.planningReportRequestsService.getReportLegend().pipe(shareReplay(1));

    this.initialize();
    this.initializeReportData();
  }

  public getUserRepresentationById(id: string): Observable<string> {
    return this.store.select(UsersState.getById(id)).pipe(
      map(user => getUserTextRepresentation(user)),
      first()
    );
  }

  public getTeamsRepresentation(pairs: ValuePair[]): string {
    return (!isNullOrUndefined(pairs) ? pairs : []).map(pair => pair.value).join(', ');
  }

  public refresh(): void {
    this.refresh$.next();
  }

  public refreshSortOrderForColumn(targetColumn: Column): void {
    const sortOrder: SortOrder = targetColumn.sortOrder;
    for (const column of this.workPlanColumnsService.columns) {
      column.sortOrder = SortOrder.None;
    }

    targetColumn.sortOrder = sortOrder;
    this.refresh$.next();
  }

  public trackByFn(_: number, model: RowDataWorkPlanReport): string {
    return model.userId + model.taskId;
  }

  public ngAfterViewInit(): void {
    this.renderer.listen(this.wrapper.nativeElement, 'scroll', () => this.adjustScrolling());
  }

  public resetAllFilters(): void {
    this.workPlanColumnsService.columns.every(column => (column.filteredItems = new Set<string>()));
    this.refresh$.next();
  }

  public openTaskInfo(taskId: string): void {
    this.hasTasksReadPermission$.pipe(take(1), filterTruthy()).subscribe(() => {
      this.drawersService.open<TaskDetailComponent, TaskDetailDrawerData>(TaskDetailComponent, {
        data: {
          taskId,
          canEdit: true
        },
        float: 'right',
        closeOnBackdropClick: true,
        hasBackdrop: true
      });
    });
  }

  public getColumnsVisibilityFromLocalStorage(): Map<string, boolean> {
    return new Map(JSON.parse(getFromLocalStorage(`${WORK_PLAN_REPORT_COLUMNS_VISIBILITY}-${this.currentUserId}`)));
  }

  public saveColumnsVisibilityToLocalStorage(): void {
    setToLocalStorage(
      `${WORK_PLAN_REPORT_COLUMNS_VISIBILITY}-${this.currentUserId}`,
      JSON.stringify(Array.from(this.columnsVisibilityMap.entries()))
    );
  }

  public setColumnsVisibility(columns: Column[]): void {
    columns.forEach((column: Column) => this.columnsVisibilityMap.set(column.entityName, column.isVisible));
    this.saveColumnsVisibilityToLocalStorage();
  }

  public ngOnDestroy(): void {
    this.unsubscribe$.next();
    this.unsubscribe$.complete();
  }

  private initializeReportData(): void {
    const getDaysOff: (durationInput: Duration) => Observable<boolean[]> = (
      durationInput: Duration
    ): Observable<boolean[]> =>
      of(durationInput).pipe(
        map(duration => eachDay(duration.start, duration.end)),
        map(daysCollection => {
          return daysCollection.map(day => this.calendarService.isHoliday(day));
        }),
        switchMap(requests => forkJoin(requests))
      );
    // refactor
    const getEmptyRowData: (legend: ReportLegendModel, durationInput: Duration) => Observable<RowDataWorkPlanReport> = (
      legend: ReportLegendModel,
      durationInput: Duration
    ): Observable<RowDataWorkPlanReport> =>
      getDaysOff(durationInput).pipe(
        switchMap(dayOffFlags => from(dayOffFlags)),
        map(isDayOff => ({
          isDayOff,
          plannedMinutes: null,
          actualMinutes: null,
          serviceTaskShortName: null,
          isInTaskRange: undefined
        })),
        toArray(),
        map(
          (cells: RowDataCellWorkPlanReport[]) =>
            (({
              taskId: legend.taskId,
              userId: legend.userId,
              userTaskId: legend.userTaskId,
              taskDateRange: parseDurationFromBackend(legend.taskDateRange),
              cells
            } as any) as RowDataWorkPlanReport)
        )
      );

    const combinedReportData$: Observable<RowDataWorkPlanReport[]> = combineLatest([
      this.selectedTimePeriodService.timePeriod$,
      this.reportStaticLegendData$
    ]).pipe(
      takeUntil(this.unsubscribe$),
      tap(() => this.loading$.next(true)),
      switchMap(([duration, legendData]) => {
        const rowsRequests: Observable<RowDataWorkPlanReport>[] = legendData.map((legendModel: ReportLegendModel) =>
          getEmptyRowData(legendModel, duration)
        );

        return forkJoin([
          of(duration),
          rowsRequests.length === 0 ? of([]) : forkJoin(rowsRequests),
          requestWrapper(this.planningReportRequestsService.getReportData(duration))
        ]);
      }),
      map(([duration, dataRows, reportData]: [Duration, RowDataWorkPlanReport[], ReportDataModel[]]) => {
        for (const dataItem of reportData) {
          const targetRow: RowDataWorkPlanReport = dataRows.find((row: RowDataWorkPlanReport) => {
            return row.userTaskId === dataItem.userTaskId;
          });
          for (const day of dataItem.days) {
            const index: number = differenceInCalendarDays(day.date, duration.start);
            if (isNullOrUndefined(targetRow)) {
              continue;
            }
            const targetCell: RowDataCellWorkPlanReport = targetRow.cells[index];
            targetCell.plannedMinutes = day.plannedMinutes;
            targetCell.actualMinutes = day.actualMinutes;
            targetCell.serviceTaskShortName = day.serviceTaskShortName;
            targetCell.isInTaskRange =
              day.date >= targetRow.taskDateRange.start && day.date <= targetRow.taskDateRange.end;
          }
        }

        return dataRows;
      })
    );

    this.dynamicReportData$ = combineLatest([this.filteredStaticData$, combinedReportData$]).pipe(
      takeUntil(this.unsubscribe$),
      map(([filteredStaticData, combinedReportData]) => {
        return filteredStaticData.map(staticRow => {
          return combinedReportData.find(dynamicDataRow => {
            return dynamicDataRow.userTaskId === staticRow.userTaskId;
          });
        });
      }),
      tap(() => this.loading$.next(false)),
      shareReplay(1)
    );
  }

  private initialize(): void {
    this.workPlanColumnsService.projectNameColumn = this.createColumn('Проект', {
      isValuePair: true,
      isLazyLoading: false,
      propertyName: 'projectName',
      hasFilter: true,
      hasSorting: true,
      isVisible: true,
      entityName: 'projectNameCol'
    });
    this.workPlanColumnsService.projectColumn = this.createColumn('Шифр проекта', {
      isValuePair: true,
      isLazyLoading: false,
      propertyName: 'project',
      hasFilter: true,
      hasSorting: true,
      isVisible: false,
      entityName: 'projectWidthCol'
    });
    this.workPlanColumnsService.stageColumn = this.createColumn('Название этапа', {
      isValuePair: true,
      isLazyLoading: false,
      propertyName: 'stage',
      hasFilter: true,
      hasSorting: true,
      isVisible: false,
      entityName: 'stageCol'
    });
    this.workPlanColumnsService.markColumn = this.createColumn('Название марки', {
      isValuePair: true,
      isLazyLoading: false,
      propertyName: 'stageMark',
      hasFilter: true,
      hasSorting: true,
      isVisible: false,
      entityName: 'stageMarkCol'
    });
    this.workPlanColumnsService.taskColumn = this.createColumn('Название задачи', {
      isValuePair: true,
      isLazyLoading: false,
      propertyName: 'task',
      hasFilter: true,
      hasSorting: true,
      isVisible: true,
      entityName: 'taskCol'
    });
    this.workPlanColumnsService.userTaskStatusColumn = this.createColumn('Статус задачи', {
      isValuePair: true,
      isLazyLoading: false,
      propertyName: 'userTaskStatus',
      hasFilter: true,
      hasSorting: true,
      isVisible: true,
      entityName: 'userTaskStatusCol'
    });
    this.workPlanColumnsService.employeeColumn = this.createColumn('Исполнитель', {
      isValuePair: false,
      isLazyLoading: true,
      propertyName: 'user',
      hasFilter: true,
      hasSorting: true,
      isVisible: true,
      entityName: 'employeeCol'
    });
    this.workPlanColumnsService.teamsColumn = this.createColumn('Подразделение', {
      isValuePair: true,
      isLazyLoading: false,
      propertyName: 'teams',
      hasFilter: true,
      hasSorting: true,
      isVisible: false,
      entityName: 'teamsCol'
    });
    this.startColumn = this.createColumn('Начало', {
      isValuePair: false,
      isLazyLoading: false,
      propertyName: 'taskDateRange.start',
      hasFilter: false,
      hasSorting: true,
      isVisible: false,
      entityName: 'startDateCol'
    });
    this.endColumn = this.createColumn('Окончание', {
      isValuePair: false,
      isLazyLoading: false,
      propertyName: 'taskDateRange.end',
      hasFilter: false,
      hasSorting: true,
      isVisible: false,
      entityName: 'endDateCol'
    });

    this.workPlanColumnsService.columns = [
      this.workPlanColumnsService.projectNameColumn,
      this.workPlanColumnsService.projectColumn,
      this.workPlanColumnsService.stageColumn,
      this.workPlanColumnsService.markColumn,
      this.workPlanColumnsService.taskColumn,
      this.workPlanColumnsService.userTaskStatusColumn,
      this.workPlanColumnsService.employeeColumn,
      this.workPlanColumnsService.teamsColumn,
      this.startColumn,
      this.endColumn
    ];

    this.workPlanColumnsService.employeeColumn.filterPredicate = (model: ReportLegendModel): boolean => {
      return (
        this.workPlanColumnsService.employeeColumn.filteredItems.size === 0 ||
        this.workPlanColumnsService.employeeColumn.filteredItems.has(model.userId)
      );
    };

    this.workPlanColumnsService.teamsColumn.filterPredicate = (model: ReportLegendModel): boolean => {
      return (
        this.workPlanColumnsService.teamsColumn.filteredItems.size === 0 ||
        model.teams.some(team => this.workPlanColumnsService.teamsColumn.filteredItems.has(team.id))
      );
    };

    const allUsers$: Observable<UserShortModel[]> = this.users$.pipe(first());

    const reportUsers$: Observable<Set<string>> = this.reportStaticLegendData$.pipe(
      first(),
      switchMap(pairs => from(pairs)),
      map(pair => pair.userId),
      toArray(),
      map(array => new Set<string>(array))
    );

    forkJoin([allUsers$, reportUsers$])
      .pipe(
        map(([allUsers, reportUsers]) => allUsers.filter(user => reportUsers.has(user.id))),
        map(users =>
          users.map(user => ({
            id: user.id,
            value: getUserTextRepresentation(user)
          }))
        )
      )
      .subscribe(userPairs => (this.workPlanColumnsService.employeeColumn.values = userPairs));

    this.filteredStaticData$ = this.reportStaticLegendData$.pipe(
      repeatLastValueWhen(this.refresh$),
      map(rows => {
        const allColumnsNotFiltered: boolean = this.workPlanColumnsService.columns.every(
          column => column.filteredItems.size === 0
        );
        if (allColumnsNotFiltered) {
          return rows;
        }

        const checkPredicate: (row: ReportLegendModel) => boolean = (row: ReportLegendModel): boolean =>
          this.workPlanColumnsService.columns.every(column => {
            return column.filterPredicate(row);
          });

        return rows.filter(row => checkPredicate(row));
      }),
      map(rows => {
        const targetColumn: Column = this.workPlanColumnsService.columns.find(
          column => column.sortOrder !== SortOrder.None
        );

        const sortedColumn: () => ReportLegendModel[] = (): ReportLegendModel[] => {
          const sorted: ReportLegendModel[] = targetColumn.sortFunction(rows);
          return targetColumn.sortOrder === SortOrder.Descending ? sorted : sorted.reverse();
        };

        return !isNullOrUndefined(targetColumn) ? sortedColumn() : rows;
      })
    );

    this.empty$ = this.filteredStaticData$.pipe(map(displayData => displayData.length === 0));

    if (this.columnsVisibilityMap.size === 0) {
      this.setColumnsVisibility(this.workPlanColumnsService.columns);
    }
  }

  private createColumn(name: string, options: ColumnOptions): Column {
    const getSortedValue: (row: ReportLegendModel, field: string) => string = (
      row: ReportLegendModel,
      field: string
    ): string => {
      const value: string = lodashGet(row, field);

      return !isNullOrUndefined(value) ? value.toLowerCase() : value;
    };

    const getSortedStatuses: (row: ReportLegendModel, field: string) => number = (
      row: ReportLegendModel,
      field: string
    ): number => {
      const value: TaskStatus = lodashGet(row, field);
      const sortKey: number = STATUSES_SORTING_MAP.get(value);

      return !isNullOrUndefined(sortKey) ? sortKey : undefined;
    };

    const getSortedTeams: (row: ReportLegendModel) => string = (row: ReportLegendModel): string => {
      if (Array.isArray(row.teams) && row.teams.length !== 0) {
        return row.teams[0].value.toLocaleLowerCase();
      }
      return '';
    };

    const result: Column = {
      name,
      values: [],
      sortOrder: SortOrder.None,
      sortFunction: (rows: ReportLegendModel[]): ReportLegendModel[] => {
        if (options.isValuePair) {
          if (options.propertyName === 'userTaskStatus') {
            return sortBy(rows, [
              (row: ReportLegendModel): number => getSortedStatuses(row, `${options.propertyName}.value`)
            ]);
          }

          if (options.propertyName === 'teams') {
            return sortBy(rows, [(row: ReportLegendModel): string => getSortedTeams(row)]);
          }

          return sortBy(rows, [
            (row: ReportLegendModel): string => getSortedValue(row, `${options.propertyName}.value`)
          ]);
        } else if (options.isLazyLoading) {
          const sortedResultRows: ReportLegendModel[] = [];
          const sortedValues: ValuePair[] = sortBy(result.values, [
            (valuePair: ValuePair): string => valuePair.value.toLowerCase()
          ]);

          for (const value of sortedValues) {
            for (const row of rows) {
              if (row.userId === value.id) {
                sortedResultRows.push(row);
              }
            }
          }

          return sortedResultRows;
        } else {
          return sortBy(rows, [(row: ReportLegendModel): string => getSortedValue(row, options.propertyName)]);
        }
      },
      hasFilter: options.hasFilter,
      hasSorting: options.hasSorting,
      filterPredicate: (pair: ReportLegendModel): boolean => {
        if (!options.hasFilter) {
          return true;
        }

        const checkPredicate: (checkPair: ValuePair) => boolean = (checkPair: ValuePair): boolean => {
          if (result.filteredItems.size === 0) {
            return true;
          }
          return !isNullOrUndefined(checkPair) && result.filteredItems.has(checkPair.id);
        };
        const keyValue: any = get(pair, options.propertyName, null);

        return Array.isArray(keyValue)
          ? keyValue.length === 0 || keyValue.some(checkPredicate)
          : checkPredicate(keyValue);
      },
      filteredItems: new Set(),
      isVisible: options.isVisible,
      entityName: options.entityName
    };

    if (options.propertyName === 'userTaskStatus') {
      this.getDataObservable(options.propertyName).subscribe(valuePairs => {
        return (result.values = valuePairs.map(valuePair => ({
          ...valuePair,
          value: this.translatePipe.transform(getFormattedTranslationKey(`TASK_STATUS.${valuePair.value}`))
        })));
      });
    }

    if (options.isValuePair && options.propertyName !== 'userTaskStatus') {
      this.getDataObservable(options.propertyName).subscribe(valuePairs => (result.values = valuePairs));
    }

    return result;
  }

  private getDataObservable(propertyName: string): Observable<ValuePair[]> {
    return this.reportStaticLegendData$.pipe(
      first(),
      switchMap(reportData => from(reportData)),
      pluck(propertyName),
      map((pairs: ValuePair | ValuePair[]) => (Array.isArray(pairs) ? from(pairs) : of(pairs))),
      mergeAll(),
      filter(pair => !isNil(pair)),
      distinct((pair: ValuePair) => pair.id),
      toArray()
    );
  }

  private adjustScrolling(): void {
    const newScrollTop: any = this.wrapper.nativeElement.scrollTop;
    if (this.previousScrollTop !== newScrollTop) {
      this.previousScrollTop = newScrollTop;
      this.dataView.nativeElement.scrollTop = newScrollTop;
    }
  }
}
