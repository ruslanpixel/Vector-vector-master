import { ChangeDetectionStrategy, Component } from '@angular/core';
import { ColDef, ValueGetterParams } from 'ag-grid-community';
import { Observable, Subject, Subscription } from 'rxjs';
import { tap } from 'rxjs/operators';

import { AnalyticsBaseTableComponent } from '../classes/abstract';
import { AnalyticsTaskCellComponent, AnalyticsTextCellComponent, AnalyticsTimeCellComponent } from '../components';
import { TasksRowModel } from '../models';
import { AnalyticsTasksExcelReportService } from '../services/analytics-tasks-excel-report.service';
import { AnalyticsUserTasksDataService } from '../services/analytics-user-tasks-data.service';

/** @deprecated */

@Component({
  selector: 'app-analytics-user-tasks-table',
  templateUrl: './analytics-user-tasks-table.component.html',
  styleUrls: ['./analytics-user-tasks-table.component.scss'],
  changeDetection: ChangeDetectionStrategy.OnPush,
  providers: [AnalyticsUserTasksDataService, AnalyticsTasksExcelReportService]
})
export class AnalyticsUserTasksTableComponent extends AnalyticsBaseTableComponent<TasksRowModel> {
  public readonly rowData$: Observable<TasksRowModel[]> = this.analyticsUserTasksDataService.filteredTasksData$;
  public readonly pinnedBottomRowData$: Subject<TasksRowModel[]> = new Subject<TasksRowModel[]>();
  public readonly columnDefinitions: ColDef[];
  constructor(
    public readonly analyticsTasksExcelReportService: AnalyticsTasksExcelReportService,
    private readonly analyticsUserTasksDataService: AnalyticsUserTasksDataService
  ) {
    super();
    this.columnDefinitions = [
      {
        headerName: 'Задачи',
        field: 'taskName',
        comparator: this.textComparator,
        cellRendererFramework: AnalyticsTaskCellComponent
      },
      {
        headerName: 'План, чел.ч',
        field: 'totalPlannedMinutes',
        minWidth: 108,
        maxWidth: 108,
        cellRendererFramework: AnalyticsTimeCellComponent
      },
      {
        headerName: 'Акцептованный факт, чел.ч',
        field: 'totalAcceptedActualMinutes',
        minWidth: 220,
        maxWidth: 220,
        cellRendererFramework: AnalyticsTimeCellComponent
      },
      {
        headerName: 'Неакцептованный факт, чел.ч',
        field: 'totalNotAcceptedActualMinutes',
        minWidth: 230,
        maxWidth: 230,
        cellRendererFramework: AnalyticsTimeCellComponent
      },
      {
        headerName: 'Процент выполнения',
        field: 'deviation',
        headerTooltip: 'Процент выполнения плановых трудозатрат, %',
        comparator: this.percentageComparator,
        minWidth: 180,
        maxWidth: 180,
        cellRendererFramework: AnalyticsTextCellComponent,
        valueGetter: (params: ValueGetterParams): string => this.calculateDeviation(params)
      }
    ];
  }

  protected updateBottomRow(): Subscription {
    return this.rowData$
      .pipe(
        tap((rowData: TasksRowModel[]) => {
          this.clearTotalTime();
          rowData.forEach((row: TasksRowModel) => {
            this.totalPlannedTime += row.totalPlannedMinutes;
            this.totalAcceptedActualTime += row.totalAcceptedActualMinutes;
            this.totalNotAcceptedActualTime += row.totalNotAcceptedActualMinutes;
          });
        })
      )
      .subscribe(() => {
        this.pinnedBottomRowData$.next([
          {
            taskId: '',
            taskName: 'Всего',
            totalPlannedMinutes: this.totalPlannedTime,
            totalAcceptedActualMinutes: this.totalAcceptedActualTime,
            totalNotAcceptedActualMinutes: this.totalNotAcceptedActualTime
          }
        ]);
      });
  }
}
