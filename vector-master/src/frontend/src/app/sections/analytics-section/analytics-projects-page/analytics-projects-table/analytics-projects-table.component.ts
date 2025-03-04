import { ChangeDetectionStrategy, Component } from '@angular/core';
import { ColDef, ValueGetterParams } from 'ag-grid-community';
import { Observable, Subject, Subscription } from 'rxjs';
import { tap } from 'rxjs/operators';

import { AnalyticsBaseTableComponent } from '../../classes/abstract';
import {
  AnalyticsProjectCellComponent,
  AnalyticsTextCellComponent,
  AnalyticsTimeCellComponent
} from '../../components';
import { ProjectsRowModel } from '../../models/projects-row.model';
import { AnalyticsProjectsDataService } from '../../services/analytics-projects-data.service';

@Component({
  selector: 'app-analytics-projects-table',
  templateUrl: './analytics-projects-table.component.html',
  styleUrls: ['./analytics-projects-table.component.scss'],
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class AnalyticsProjectsTableComponent extends AnalyticsBaseTableComponent<ProjectsRowModel> {
  public readonly rowData$: Observable<ProjectsRowModel[]> = this.analyticsProjectsDataService.filteredProjectsData$;
  public readonly pinnedBottomRowData$: Subject<ProjectsRowModel[]> = new Subject<ProjectsRowModel[]>();
  public readonly columnDefinitions: ColDef[];

  constructor(private readonly analyticsProjectsDataService: AnalyticsProjectsDataService) {
    super();
    this.columnDefinitions = [
      {
        headerName: 'Проекты',
        field: 'projectName',
        comparator: this.textComparator,
        cellRendererFramework: AnalyticsProjectCellComponent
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
