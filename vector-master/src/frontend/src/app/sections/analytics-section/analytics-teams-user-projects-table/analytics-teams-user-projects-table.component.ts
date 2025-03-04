import { ChangeDetectionStrategy, Component } from '@angular/core';
import { ColDef, ValueGetterParams } from 'ag-grid-community';
import { Observable, Subject, Subscription } from 'rxjs';
import { tap } from 'rxjs/operators';

import { AnalyticsBaseTableComponent } from '../classes/abstract';
import { AnalyticsTextCellComponent, AnalyticsTimeCellComponent } from '../components';
import { ProjectsRowModel } from '../models';
import { AnalyticsTeamUserProjectsDataService } from '../services/analytics-team-user-projects-data.service';
import { AnalyticsTeamUsersUserExcelReportService } from '../services/analytics-team-user-projects-excel-report.service';

/** @deprecated */

@Component({
  selector: 'app-analytics-teams-user-projects-table',
  templateUrl: './analytics-teams-user-projects-table.component.html',
  styleUrls: ['./analytics-teams-user-projects-table.component.scss'],
  changeDetection: ChangeDetectionStrategy.OnPush,
  providers: [AnalyticsTeamUserProjectsDataService, AnalyticsTeamUsersUserExcelReportService]
})
export class AnalyticsTeamsUserProjectsTableComponent extends AnalyticsBaseTableComponent<ProjectsRowModel> {
  public readonly rowData$: Observable<ProjectsRowModel[]> = this.analyticsTeamUserProjectsDataService
    .filteredTeamUserProjectsData$;
  public readonly pinnedBottomRowData$: Subject<ProjectsRowModel[]> = new Subject<ProjectsRowModel[]>();
  public readonly columnDefinitions: ColDef[];
  constructor(
    public readonly analyticsTeamUsersUserExcelReportService: AnalyticsTeamUsersUserExcelReportService,
    private readonly analyticsTeamUserProjectsDataService: AnalyticsTeamUserProjectsDataService
  ) {
    super();
    this.columnDefinitions = [
      {
        headerName: 'Проекты',
        field: 'projectName',
        comparator: this.textComparator,
        cellRendererFramework: AnalyticsTextCellComponent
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
        tap((rowData: ProjectsRowModel[]) => {
          this.clearTotalTime();
          rowData.forEach((row: ProjectsRowModel) => {
            this.totalPlannedTime += row.totalPlannedMinutes;
            this.totalAcceptedActualTime += row.totalAcceptedActualMinutes;
            this.totalNotAcceptedActualTime += row.totalNotAcceptedActualMinutes;
          });
        })
      )
      .subscribe(() => {
        this.pinnedBottomRowData$.next([
          {
            projectId: '',
            projectName: 'Всего',
            totalPlannedMinutes: this.totalPlannedTime,
            totalAcceptedActualMinutes: this.totalAcceptedActualTime,
            totalNotAcceptedActualMinutes: this.totalNotAcceptedActualTime
          }
        ]);
      });
  }
}
