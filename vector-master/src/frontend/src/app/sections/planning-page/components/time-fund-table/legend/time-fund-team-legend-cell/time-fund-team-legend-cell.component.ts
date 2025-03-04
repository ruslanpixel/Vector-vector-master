import { AsyncPipe } from '@angular/common';
import { ChangeDetectionStrategy, Component, ViewEncapsulation } from '@angular/core';
import { PlanningTimeFundRowData, PlanningTimeFundTeamWithServiceTasks } from '@app/declarations';
import { isNullOrUndefined } from '@app/functions';
import { PlanningTimeFundRowsService } from '@app/sections/planning-page/services/planning-time-fund-rows.service';
import { ICellRendererAngularComp } from 'ag-grid-angular';
import { ICellRendererParams } from 'ag-grid-community';
import { Observable } from 'rxjs';
import { filter, map, shareReplay } from 'rxjs/operators';

@Component({
  selector: 'app-time-fund-team-legend-cell',
  templateUrl: './time-fund-team-legend-cell.component.html',
  styleUrls: ['./time-fund-team-legend-cell.component.scss'],
  encapsulation: ViewEncapsulation.Emulated,
  changeDetection: ChangeDetectionStrategy.OnPush,
  providers: [AsyncPipe]
})
export class TimeFundTeamLegendCellComponent implements ICellRendererAngularComp {
  public rowId: string;
  public row$: Observable<PlanningTimeFundRowData<PlanningTimeFundTeamWithServiceTasks>>;
  public data$: Observable<PlanningTimeFundTeamWithServiceTasks>;

  constructor(protected readonly planningTimeFundRowsService: PlanningTimeFundRowsService) {}

  public refresh(): boolean {
    return true;
  }

  public agInit(params: ICellRendererParams): void {
    this.rowId = params.data.id;

    this.row$ = this.planningTimeFundRowsService.timeFundRowsMap$.pipe(
      map((planningRowsMap: Map<string, PlanningTimeFundRowData<PlanningTimeFundTeamWithServiceTasks>>) =>
        planningRowsMap.get(params.data.id)
      ),
      shareReplay(1)
    );

    this.data$ = this.row$.pipe(
      filter((row: PlanningTimeFundRowData<PlanningTimeFundTeamWithServiceTasks>) => !isNullOrUndefined(row)),
      map((row: PlanningTimeFundRowData<PlanningTimeFundTeamWithServiceTasks>) => row.data)
    );
    this.refresh();
  }

  public expansionToggle(): void {
    this.planningTimeFundRowsService.toggleRowExpansion(this.rowId);
  }
}
