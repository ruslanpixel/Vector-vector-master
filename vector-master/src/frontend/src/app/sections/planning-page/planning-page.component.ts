import {
  AfterViewInit,
  ChangeDetectionStrategy,
  Component,
  ElementRef,
  OnDestroy,
  TemplateRef,
  ViewChild,
  ViewEncapsulation
} from '@angular/core';
import { FormControl } from '@angular/forms';
import {
  CalendarHeaderCell,
  Duration,
  MultiselectionContainerBlindSpots,
  PlanningPageMode,
  PlanningRowData,
  PlanningRowType,
  PlanningTimeRow,
  TaskDateCommentsModalData
} from '@app/declarations';
import { DrawersService } from '@app/features/drawer/services/drawers.service';
import { ModalsService } from '@app/features/modal/services/modals.service';
import { dateClearTime, isNullOrUndefined, isPlanningUserTaskRow } from '@app/functions';
import { durationValidator } from '@app/functions/validators/duration.valudator';
import { TaskDateCommentsModalComponent } from '@app/modals';
import { SelectedTimePeriodService, TimeSheetHeaderService } from '@app/services';
import { PlanningFilterActions } from '@app/stores';
import {
  DatagridColDef,
  DatagridDomLayouts,
  DatagridManipulator,
  DatagridManipulatorConfiguration,
  DatagridTemplateRendererComponent,
  DatagridThemes
} from '@meistersoft/pupakit';
import { Store } from '@ngxs/store';
import { CellClickedEvent } from 'ag-grid-community';
import { Observable, Subscription } from 'rxjs';
import { delay, filter, map, take, tap } from 'rxjs/operators';

import { TimeFundComponent } from './components/time-fund/time-fund.component';
import { PlanningExcelReportService } from './services/planning-excel-report.service';
import { PlanningMultiselectionService } from './services/planning-multiselection.service';
import { PlanningRowsService } from './services/planning-rows.service';
import { PlanningTimeService } from './services/planning-time.service';

const PROJECT_CELL_HEIGHT_PX: number = 117;
const LEGEND_WIDTH: number = 480;
const DEFAULT_BLIND_SPOT: number = 16;
const LOADER_MINIMUM_VISIBILITY_TIME_MS: number = 800;

@Component({
  selector: 'app-planning-page',
  templateUrl: './planning-page.component.html',
  styleUrls: ['./planning-page.component.scss'],
  encapsulation: ViewEncapsulation.Emulated,
  changeDetection: ChangeDetectionStrategy.OnPush,
  providers: [
    TimeSheetHeaderService,
    PlanningRowsService,
    PlanningMultiselectionService,
    PlanningTimeService,
    PlanningExcelReportService
  ]
})
export class PlanningPageComponent implements AfterViewInit, OnDestroy {
  @ViewChild('calendarHeaderCell') public calendarHeaderCellRef: TemplateRef<HTMLElement>;
  @ViewChild('calendarCell') public calendarCellRef: TemplateRef<HTMLElement>;
  @ViewChild('legendCell') public legendCellRef: TemplateRef<HTMLElement>;

  public readonly isEmpty$: Observable<boolean> = this.planningRowsService.planningRowsMap$.pipe(
    map((planningRowsMap: Map<string, PlanningRowData>) => planningRowsMap.size === 0)
  );

  public readonly isLoading$: Observable<boolean> = this.planningRowsService.isLoading$;

  public readonly planningPageMode: typeof PlanningPageMode = PlanningPageMode;
  public readonly mode$: Observable<PlanningPageMode> = this.planningRowsService.mode$;

  public readonly durationSelector: FormControl = new FormControl();

  public readonly datagridManipulator: DatagridManipulator<PlanningRowData> = new DatagridManipulator(
    new DatagridManipulatorConfiguration({
      theme: DatagridThemes.None,
      domLayout: DatagridDomLayouts.Normal,
      gridOptions: {
        immutableData: true,
        animateRows: false,
        headerHeight: PROJECT_CELL_HEIGHT_PX,
        rowBuffer: 0,
        suppressRowClickSelection: true,
        suppressCellSelection: true,
        getRowHeight: ({ data }: { data: PlanningRowData }) => {
          switch (data.type) {
            case PlanningRowType.UserTask:
              return 64;
            case PlanningRowType.StageMark:
              return 64;
            case PlanningRowType.Stage:
              return 54;
            case PlanningRowType.Project:
            default:
              return PROJECT_CELL_HEIGHT_PX;
          }
        },
        onCellClicked: (event: CellClickedEvent) => this.cellClickedEventHandler(event)
      },
      rowTrackByFn: (row: PlanningRowData) => `${row.id} ${row.expanded}`
    })
  );

  private readonly colDefs$: Observable<DatagridColDef[]> = this.timesheetHeaderService.calendarHeaderCells.pipe(
    map((calendarHeaderCells: CalendarHeaderCell[]) => {
      const calendarColumns: DatagridColDef[] = calendarHeaderCells.map((_: CalendarHeaderCell, index: number) =>
        this.generateCalendarColumn(index)
      );

      return [this.generateLegendColumn(), ...calendarColumns];
    })
  );

  private readonly subscription: Subscription = new Subscription();

  constructor(
    public readonly planningExcelReportService: PlanningExcelReportService,
    private readonly store: Store,
    private readonly timesheetHeaderService: TimeSheetHeaderService,
    private readonly planningRowsService: PlanningRowsService,
    private readonly planningTimeService: PlanningTimeService,
    private readonly selectedTimePeriodService: SelectedTimePeriodService,
    private readonly planningMultiselectionService: PlanningMultiselectionService,
    private readonly elementRef: ElementRef<HTMLElement>,
    private readonly drawersService: DrawersService,
    private readonly modalsService: ModalsService
  ) {}

  public ngAfterViewInit(): void {
    this.subscription
      .add(this.handleRowsChanges())
      .add(this.handleColDefsChanges())
      .add(this.setInitialDurationAndValidator());
    this.handleDurationSelectorValueChanges();
    const blindSpots: MultiselectionContainerBlindSpots = {
      top: PROJECT_CELL_HEIGHT_PX,
      right: DEFAULT_BLIND_SPOT,
      bottom: DEFAULT_BLIND_SPOT,
      left: LEGEND_WIDTH
    };
    this.planningMultiselectionService.listenContainer(this.elementRef.nativeElement, blindSpots);
  }

  public ngOnDestroy(): void {
    this.subscription.unsubscribe();
    this.store.dispatch(new PlanningFilterActions.Clear());
  }

  public setActiveMode(mode: PlanningPageMode): void {
    this.planningRowsService.mode$.next(mode);
  }

  public openTimeFund(): void {
    this.drawersService.open(TimeFundComponent, {
      data: null,
      float: 'right',
      closeOnBackdropClick: true,
      hasBackdrop: true
    });
  }

  private setInitialDurationAndValidator(): Subscription {
    return this.selectedTimePeriodService.timePeriod$.pipe(take(1)).subscribe((duration: Duration) => {
      this.durationSelector.setValue(duration);
      this.durationSelector.setValidators(durationValidator());
    });
  }
  private handleDurationSelectorValueChanges(): void {
    this.subscription.add(
      this.durationSelector.valueChanges
        .pipe(filter(() => isNullOrUndefined(this.durationSelector.errors)))
        .subscribe((duration: Duration) => {
          this.planningRowsService.isLoading$.next(true);
          this.store.dispatch(new PlanningFilterActions.Update(duration, 'duration'));
        })
    );
  }

  private handleRowsChanges(): Subscription {
    return this.planningRowsService.planningRowsMap$
      .pipe(
        tap((rowsMap: Map<string, PlanningRowData>) =>
          this.datagridManipulator.setRowData(Array.from(rowsMap.values()))
        ),
        delay(LOADER_MINIMUM_VISIBILITY_TIME_MS)
      )
      .subscribe(() => this.planningRowsService.isLoading$.next(false));
  }

  private handleColDefsChanges(): Subscription {
    return this.colDefs$.subscribe((colDefs: DatagridColDef[]) => this.datagridManipulator.setColDefs(colDefs));
  }

  private generateLegendColumn(): DatagridColDef {
    return {
      isAvailableInSettings: false,
      colId: 'legend',
      width: LEGEND_WIDTH,
      suppressMovable: true,
      pinned: 'left',
      cellRendererFramework: DatagridTemplateRendererComponent,
      cellRendererParams: {
        templateRef: this.legendCellRef
      }
    };
  }

  private generateCalendarColumn(index: number): DatagridColDef {
    return {
      isAvailableInSettings: false,
      colId: index.toString(),
      width: 58,
      suppressMovable: true,
      headerComponentFramework: DatagridTemplateRendererComponent,
      headerComponentParams: {
        templateRef: this.calendarHeaderCellRef
      },
      cellRendererFramework: DatagridTemplateRendererComponent,
      cellRendererParams: {
        templateRef: this.calendarCellRef
      }
    };
  }

  private cellClickedEventHandler(event: CellClickedEvent): void {
    const columnId: string = event.column.getColId();
    if (columnId === 'legend') {
      return;
    }

    const rowData: PlanningRowData = event.data;
    const eventTarget: EventTarget = event.event.target;

    if (
      !isPlanningUserTaskRow(rowData) ||
      (PlanningPageComponent.isHTMLElement(eventTarget) && !eventTarget.classList.contains('comments-icon'))
    ) {
      return;
    }

    event.event.preventDefault();
    event.event.stopPropagation();

    const columnIndex: number = Number(columnId);

    this.planningTimeService.highlightedTimeRows$
      .pipe(
        take(1),
        map((highlightedTimeRows: Map<string, PlanningTimeRow>) => highlightedTimeRows.get(rowData.id))
      )
      .subscribe((row: PlanningTimeRow) =>
        this.openDayCommentsModal(
          rowData.data.userTaskId,
          rowData.data.taskId,
          dateClearTime(row.cells[columnIndex].date)
        )
      );
  }

  private openDayCommentsModal(userTaskId: string, taskId: string, date: Date): void {
    this.modalsService.open<TaskDateCommentsModalComponent, TaskDateCommentsModalData, null>(
      TaskDateCommentsModalComponent,
      {
        hasBackdrop: true,
        closeOnBackdropClick: true,
        data: {
          userTaskId,
          taskId,
          date
        }
      }
    );
  }

  private static isHTMLElement(eventTarget: EventTarget): eventTarget is HTMLElement {
    return !isNullOrUndefined(eventTarget['classList']);
  }
}
