import { ChangeDetectionStrategy, Component } from '@angular/core';
import { ColDef, ValueGetterParams } from 'ag-grid-community';
import { Observable, Subject, Subscription } from 'rxjs';
import { tap } from 'rxjs/operators';

import { AnalyticsBaseTableComponent } from '../../classes/abstract';
import { AnalyticsTextCellComponent, AnalyticsTimeCellComponent, AnalyticsUserCellComponent } from '../../components';
import { UsersRowModel } from '../../models';
import { AnalyticsTeamUsersDataService } from '../../services/analytics-team-users-data.service';

@Component({
  selector: 'app-analytics-team-users-table',
  templateUrl: './analytics-team-users-table.component.html',
  styleUrls: ['./analytics-team-users-table.component.scss'],
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class AnalyticsTeamUsersTableComponent extends AnalyticsBaseTableComponent<UsersRowModel> {
  public readonly pinnedBottomRowData$: Subject<UsersRowModel[]> = new Subject<UsersRowModel[]>();
  public readonly rowData$: Observable<UsersRowModel[]> = this.analyticsTeamUsersDataService.filteredUsersData$;
  public readonly columnDefinitions: ColDef[];

  constructor(private readonly analyticsTeamUsersDataService: AnalyticsTeamUsersDataService) {
    super();
    this.columnDefinitions = [
      {
        headerName: 'Сотрудники',
        field: 'userName',
        comparator: this.textComparator,
        cellRendererFramework: AnalyticsUserCellComponent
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
        tap((rowData: UsersRowModel[]) => {
          this.clearTotalTime();
          rowData.forEach((row: UsersRowModel) => {
            this.totalPlannedTime += row.totalPlannedMinutes;
            this.totalAcceptedActualTime += row.totalAcceptedActualMinutes;
            this.totalNotAcceptedActualTime += row.totalNotAcceptedActualMinutes;
          });
        })
      )
      .subscribe(() => {
        this.pinnedBottomRowData$.next([
          {
            userId: '',
            userName: 'Всего',
            totalPlannedMinutes: this.totalPlannedTime,
            totalAcceptedActualMinutes: this.totalAcceptedActualTime,
            totalNotAcceptedActualMinutes: this.totalNotAcceptedActualTime
          }
        ]);
      });
  }
}
