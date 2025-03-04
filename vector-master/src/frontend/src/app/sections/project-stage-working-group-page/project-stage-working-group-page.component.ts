import { ChangeDetectionStrategy, Component, OnDestroy, ViewEncapsulation } from '@angular/core';
import { Router } from '@angular/router';
import {
  HeaderFilterModel,
  PermissionName,
  PermissionType,
  RichMarkWithTasksModel,
  RichTaskModel,
  StageMarkDrawerData,
  TaskDetailDrawerData,
  TeamShortModel,
  ValuePair,
  WorkingGroupTableRow
} from '@app/declarations';
import { StageMarkDetailComponent } from '@app/drawers/stage-mark-detail';
import { TaskDetailComponent } from '@app/drawers/task-detail';
import { DrawersService } from '@app/features/drawer/services/drawers.service';
import { filterTruthy, getPermissionString, isNullOrUndefined, sortValuePairs } from '@app/functions';
import { WorkingGroupDataService } from '@app/services/working-group-data.service';
import { CurrentUserState } from '@app/stores';
import { Store } from '@ngxs/store';
import { CellClickedEvent, ColDef, GridApi } from 'ag-grid-community';
import { Observable, Subscription } from 'rxjs';
import { map, shareReplay, take } from 'rxjs/operators';

import { DateCellComponent } from './components/date-cell/date-cell.component';
import { ExpandCellComponent } from './components/expand-cell/expand-cell.component';
import { HeaderFilterCellComponent } from './components/header-filter-cell/header-filter-cell.component';
import { MarkMenuCellComponent } from './components/mark-menu-cell/mark-menu-cell.component';
import { NameCellComponent } from './components/name-cell/name-cell.component';
import { PerformerCellComponent } from './components/performer-cell/performer-cell.component';
import { StatusCellComponent } from './components/status-cell/status-cell.component';
import { WorkingGroupExcelReportService } from './services/working-group-excel-report.service';

@Component({
  selector: 'app-project-stage-working-group-page',
  templateUrl: './project-stage-working-group-page.component.html',
  styleUrls: ['./project-stage-working-group-page.component.scss'],
  encapsulation: ViewEncapsulation.Emulated,
  changeDetection: ChangeDetectionStrategy.OnPush,
  providers: [WorkingGroupExcelReportService]
})
export class ProjectStageWorkingGroupPageComponent implements OnDestroy {
  public readonly rowData$: Observable<WorkingGroupTableRow[]>;
  public readonly columnDefs: ColDef[];

  private readonly canOpenStageMark$: Observable<boolean> = this.store.select(
    CurrentUserState.hasTargetPermission(getPermissionString(PermissionName.StageMarks, PermissionType.Read))
  );

  private readonly canOpenTask$: Observable<boolean> = this.store.select(
    CurrentUserState.hasTargetPermission(getPermissionString(PermissionName.Tasks, PermissionType.Read))
  );

  private readonly subscription: Subscription = new Subscription();
  private gridApi: GridApi;

  constructor(
    public readonly workingGroupExcelReportService: WorkingGroupExcelReportService,
    private readonly store: Store,
    public readonly workingGroupDataService: WorkingGroupDataService,
    private readonly drawersService: DrawersService,
    private readonly router: Router
  ) {
    this.columnDefs = [
      {
        headerName: '',
        field: 'isExpanded',
        width: 14,
        cellRendererFramework: ExpandCellComponent,
        lockPosition: true,
        headerClass: 'working-group-table__header',
        cellClass: 'working-group-table__expand-cell'
      },
      {
        headerName: 'Наименование',
        field: 'name',
        headerComponentFramework: HeaderFilterCellComponent,
        headerComponentParams: this.getNameHeaderFilter(),
        cellRendererFramework: NameCellComponent,
        autoHeight: true,
        lockPosition: true,
        headerClass: 'working-group-table__header',
        cellClass: 'working-group-table__cell'
      },
      {
        headerName: 'Подразделение / Исполнитель',
        field: 'performer',
        headerComponentFramework: HeaderFilterCellComponent,
        headerComponentParams: this.getPerformerHeaderFilter(),
        cellRendererFramework: PerformerCellComponent,
        autoHeight: true,
        maxWidth: 350,
        lockPosition: true,
        headerClass: 'working-group-table__header',
        cellClass: 'working-group-table__cell'
      },
      {
        headerName: 'Старт',
        field: 'dateStart',
        maxWidth: 120,
        cellRendererFramework: DateCellComponent,
        lockPosition: true,
        headerClass: 'working-group-table__header',
        cellClass: 'working-group-table__cell'
      },
      {
        headerName: 'Финиш',
        field: 'dateEnd',
        maxWidth: 120,
        cellRendererFramework: DateCellComponent,
        lockPosition: true,
        headerClass: 'working-group-table__header',
        cellClass: 'working-group-table__cell'
      },
      {
        headerName: 'Статус',
        field: 'status',
        width: 70,
        cellRendererFramework: StatusCellComponent,
        lockPosition: true,
        headerClass: 'working-group-table__header',
        cellClass: 'working-group-table__cell'
      },
      {
        headerName: '',
        field: 'markData',
        width: 20,
        cellRendererFramework: MarkMenuCellComponent,
        autoHeight: true,
        lockPosition: true,
        headerClass: 'working-group-table__header',
        cellClass: 'working-group-table__cell'
      }
    ];

    this.rowData$ = this.workingGroupDataService.filteredData$.pipe(
      map((richMarksWithTasks: RichMarkWithTasksModel[]) => {
        const tableRows: WorkingGroupTableRow[] = [];
        richMarksWithTasks.forEach(richMarkWithTasks => {
          tableRows.push({
            isExpanded: richMarkWithTasks.richTasks.length > 0 ? richMarkWithTasks.isExpanded : null,
            id: richMarkWithTasks.stageMarkId,
            type: 'mark',
            name: richMarkWithTasks.markName,
            description: richMarkWithTasks.markFullName,
            performer: richMarkWithTasks.displayTeams,
            dateStart: richMarkWithTasks.dateRange.start,
            dateEnd: richMarkWithTasks.dateRange.end,
            status: richMarkWithTasks.stageMarkStatus,
            markData: {
              duration: richMarkWithTasks.dateRange,
              teamIds: richMarkWithTasks.teams.map((team: TeamShortModel) => team.id),
              tasksCount: richMarkWithTasks.richTasks.length,
              innerLimitations: richMarkWithTasks.largestChildrenPeriod
            }
          });
          if (richMarkWithTasks.isExpanded) {
            richMarkWithTasks.richTasks.forEach((richTask: RichTaskModel) => {
              tableRows.push({
                isExpanded: null,
                id: richTask.id,
                type: 'task',
                name: richTask.name,
                description: null,
                performer: richTask.displayUsers,
                dateStart: richTask.dateRange.start,
                dateEnd: richTask.dateRange.end,
                status: richTask.status,
                markData: null
              });
            });
          }
        });
        return tableRows;
      })
    );
  }

  public getRowClass({ data }: { data: WorkingGroupTableRow }): string {
    switch (data.type) {
      case 'mark': {
        return 'working-group-table__row working-group-table__row_mark';
      }
      case 'task':
      default: {
        return 'working-group-table__row working-group-table__row_task';
      }
    }
  }

  public close(): void {
    this.workingGroupDataService.clearFilters();
    this.navigateToStage();
  }

  public gridReadyHandler({ api }: { api: GridApi }): void {
    this.gridApi = api;
  }

  public normalizeTable(): void {
    this.gridApi.sizeColumnsToFit();
    this.gridApi.resetRowHeights();
  }

  public getRowNodeId(row: WorkingGroupTableRow): string {
    return row.id;
  }

  public ngOnDestroy(): void {
    this.subscription.unsubscribe();
  }

  public cellClickedHandler(event: CellClickedEvent): void {
    const openTask: boolean = event.data.type === 'task' && event.colDef.field === 'name';
    const openStageMark: boolean = event.data.type === 'mark' && event.colDef.field === 'name';

    if (openTask) {
      this.canOpenTask$.pipe(take(1), filterTruthy()).subscribe(() => {
        this.drawersService.open<TaskDetailComponent, TaskDetailDrawerData>(TaskDetailComponent, {
          data: {
            taskId: event.data.id,
            canEdit: true
          },
          float: 'right',
          closeOnBackdropClick: true,
          hasBackdrop: true
        });
      });
    }

    if (openStageMark) {
      this.canOpenStageMark$.pipe(take(1), filterTruthy()).subscribe(() => {
        const drawerData: StageMarkDrawerData = {
          stageMarkId: event.data.id,
          canEdit: true
        };

        this.drawersService.open<StageMarkDetailComponent, StageMarkDrawerData>(StageMarkDetailComponent, {
          data: drawerData,
          float: 'right',
          closeOnBackdropClick: true,
          hasBackdrop: true
        });
      });
    }
  }

  public setSearchValue(searchValue: string): void {
    this.workingGroupDataService.searchValue$.next(searchValue);
  }

  private getNameHeaderFilter(): HeaderFilterModel {
    const values$: Observable<ValuePair[]> = this.workingGroupDataService.data$.pipe(
      map((marks: RichMarkWithTasksModel[]) =>
        marks.map((mark: RichMarkWithTasksModel) => {
          return {
            id: mark.stageMarkId,
            value: mark.markName
          };
        })
      ),
      map(valuePairs => sortValuePairs(valuePairs)),
      shareReplay(1)
    );

    return {
      values: values$,
      selected: this.workingGroupDataService.filterMarksValues$
    };
  }

  private getPerformerHeaderFilter(): HeaderFilterModel {
    const values$: Observable<ValuePair[]> = this.workingGroupDataService.data$.pipe(
      map(marks => {
        const valuePairs: ValuePair[] = [];

        const checkInArray: (valuePair: ValuePair) => ValuePair = (valuePair: ValuePair): ValuePair =>
          valuePairs.find(item => item.id === valuePair.id);

        marks.forEach(mark => {
          mark.teams.forEach(team => {
            const valuePair: ValuePair = {
              id: team.id,
              value: team.name
            };
            if (isNullOrUndefined(checkInArray(valuePair))) {
              valuePairs.push(valuePair);
            }
          });
        });
        return valuePairs;
      }),
      map(valuePairs => sortValuePairs(valuePairs)),
      shareReplay(1)
    );

    return {
      values: values$,
      selected: this.workingGroupDataService.filterTeamsValues$
    };
  }

  private navigateToStage(): void {
    const url: string = this.router.url;
    const newUrl: string = url.replace('/working-group', '');
    this.router.navigate([newUrl]);
  }
}
