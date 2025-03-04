import { ChangeDetectionStrategy, Component } from '@angular/core';
import { ColDef, ValueGetterParams } from 'ag-grid-community';
import { Observable, Subject, Subscription } from 'rxjs';
import { tap } from 'rxjs/operators';

import { AnalyticsBaseTableComponent } from '../../classes/abstract';
import { AnalyticsTeamCellComponent, AnalyticsTextCellComponent, AnalyticsTimeCellComponent } from '../../components';
import { TeamsRowModel } from '../../models/teams-row.model';
import { AnalyticsProjectTeamsDataService } from '../../services/analytics-project-teams-data.service';

@Component({
  selector: 'app-analytics-project-teams-table',
  templateUrl: './analytics-project-teams-table.component.html',
  styleUrls: ['./analytics-project-teams-table.component.scss'],
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class AnalyticsProjectTeamsTableComponent extends AnalyticsBaseTableComponent<TeamsRowModel> {
  public readonly pinnedBottomRowData$: Subject<TeamsRowModel[]> = new Subject<TeamsRowModel[]>();
  public readonly rowData$: Observable<TeamsRowModel[]> = this.analyticsProjectTeamsDataService.filteredTeamsData$;
  public readonly columnDefinitions: ColDef[];

  constructor(private readonly analyticsProjectTeamsDataService: AnalyticsProjectTeamsDataService) {
    super();
    this.columnDefinitions = [
      {
        headerName: 'Подразделения',
        field: 'teamName',
        comparator: this.textComparator,
        cellRendererFramework: AnalyticsTeamCellComponent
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
        tap((rowData: TeamsRowModel[]) => {
          this.clearTotalTime();
          rowData.forEach((row: TeamsRowModel) => {
            this.totalPlannedTime += row.totalPlannedMinutes;
            this.totalAcceptedActualTime += row.totalAcceptedActualMinutes;
            this.totalNotAcceptedActualTime += row.totalNotAcceptedActualMinutes;
          });
        })
      )
      .subscribe(() => {
        this.pinnedBottomRowData$.next([
          {
            teamId: '',
            teamName: 'Всего',
            totalPlannedMinutes: this.totalPlannedTime,
            totalAcceptedActualMinutes: this.totalAcceptedActualTime,
            totalNotAcceptedActualMinutes: this.totalNotAcceptedActualTime
          }
        ]);
      });
  }
}
