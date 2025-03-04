import {
  AfterViewInit,
  ChangeDetectionStrategy,
  Component,
  ElementRef,
  Inject,
  OnDestroy,
  TemplateRef,
  ViewChild,
  ViewEncapsulation
} from '@angular/core';
import { CalendarHeaderCell, PlanningTimeFundRowData, PlanningTimeFundRowType } from '@app/declarations';
import { DrawerRef } from '@app/declarations/classes/common';
import { TimeSheetHeaderService } from '@app/services';
import {
  DatagridColDef,
  DatagridDomLayouts,
  DatagridManipulator,
  DatagridManipulatorConfiguration,
  DatagridTemplateRendererComponent,
  DatagridThemes
} from '@meistersoft/pupakit';
import { Observable, Subscription } from 'rxjs';
import { map } from 'rxjs/operators';

import { PlanningServiceTasksMultiselectionService } from '../../services/planning-service-tasks-multiselection.service';
import { PlanningTimeFundRowsService } from '../../services/planning-time-fund-rows.service';
import { TimeFundTeamLegendCellComponent } from '../time-fund-table/legend/time-fund-team-legend-cell/time-fund-team-legend-cell.component';

const DRAWER_HEADER_HEIGHT_PX: number = 143;

@Component({
  selector: 'app-time-fund',
  templateUrl: './time-fund.component.html',
  styleUrls: ['./time-fund.component.scss'],
  encapsulation: ViewEncapsulation.Emulated,
  changeDetection: ChangeDetectionStrategy.OnPush,
  providers: [TimeSheetHeaderService, PlanningTimeFundRowsService, PlanningServiceTasksMultiselectionService]
})
export class TimeFundComponent implements AfterViewInit, OnDestroy {
  @ViewChild('calendarHeaderCell') public calendarHeaderCellRef: TemplateRef<HTMLElement>;
  @ViewChild('calendarCell') public calendarCellRef: TemplateRef<HTMLElement>;
  @ViewChild('legendCell') public legendCellRef: TemplateRef<HTMLElement>;
  @ViewChild('searchCell') public searchCellRef: TemplateRef<HTMLElement>;

  public readonly datagridManipulator: DatagridManipulator<PlanningTimeFundRowData> = new DatagridManipulator(
    new DatagridManipulatorConfiguration({
      theme: DatagridThemes.None,
      domLayout: DatagridDomLayouts.Normal,
      gridOptions: {
        immutableData: true,
        animateRows: false,
        headerHeight: 70,
        rowHeight: 50,
        rowBuffer: 0,
        suppressRowClickSelection: true,
        suppressCellSelection: true,
        rowClassRules: {
          'team-row': ({ data }: { data: PlanningTimeFundRowData }) => data.type === PlanningTimeFundRowType.Team,
          'user-row-odd': ({ data }: { data: PlanningTimeFundRowData }) =>
            data.type === PlanningTimeFundRowType.User && data.innerIndex % 2 !== 0,
          'service-task-row-odd': ({ data }: { data: PlanningTimeFundRowData }) =>
            data.type === PlanningTimeFundRowType.ServiceTask && data.parent.innerIndex % 2 !== 0
        },
        fullWidthCellRendererFramework: TimeFundTeamLegendCellComponent,
        isFullWidthCell: ({ data }: { data: PlanningTimeFundRowData }) => data.type === PlanningTimeFundRowType.Team
      },
      rowTrackByFn: (row: PlanningTimeFundRowData) => `${row.id}${row.expanded}`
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
    @Inject(DrawerRef) private readonly drawerRef: DrawerRef,
    private readonly timesheetHeaderService: TimeSheetHeaderService,
    private readonly planningTimeFundRowsService: PlanningTimeFundRowsService,
    private readonly planningServiceTasksMultiselectionService: PlanningServiceTasksMultiselectionService,
    private readonly elementRef: ElementRef<HTMLElement>
  ) {}

  public ngAfterViewInit(): void {
    this.subscription.add(this.handleRowsChanges()).add(this.handleColDefsChanges());
    this.planningServiceTasksMultiselectionService.listenContainer(
      this.elementRef.nativeElement,
      DRAWER_HEADER_HEIGHT_PX
    );
  }

  public ngOnDestroy(): void {
    this.subscription.unsubscribe();
  }

  public close(): void {
    this.drawerRef.close();
  }

  public setFilterValue(filterValue: string): void {
    this.planningTimeFundRowsService.setFilterValue(filterValue);
  }

  private handleRowsChanges(): Subscription {
    return this.planningTimeFundRowsService.timeFundRowsMap$.subscribe(
      (timeFundRowsMap: Map<string, PlanningTimeFundRowData>) =>
        this.datagridManipulator.setRowData(Array.from(timeFundRowsMap.values()))
    );
  }

  private handleColDefsChanges(): Subscription {
    return this.colDefs$.subscribe((colDefs: DatagridColDef[]) => this.datagridManipulator.setColDefs(colDefs));
  }

  private generateLegendColumn(): DatagridColDef {
    return {
      isAvailableInSettings: false,
      colId: 'legend',
      width: 450,
      suppressMovable: true,
      pinned: 'left',
      headerComponentFramework: DatagridTemplateRendererComponent,
      headerComponentParams: {
        templateRef: this.searchCellRef
      },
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
}
