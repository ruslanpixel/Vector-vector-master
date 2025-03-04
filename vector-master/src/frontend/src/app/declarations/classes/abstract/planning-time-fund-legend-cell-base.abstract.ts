import { Input, OnInit } from '@angular/core';
import { PlanningTimeFundRowData } from '@app/declarations/interfaces';
import { isNullOrUndefined } from '@app/functions';
import { PlanningTimeFundRowsService } from '@app/sections/planning-page/services/planning-time-fund-rows.service';
import { Observable } from 'rxjs';
import { filter, map, shareReplay } from 'rxjs/operators';

export abstract class PlanningTimeFundLegendCellBase<RowDataT> implements OnInit {
  @Input() public rowId: string;

  public row$: Observable<PlanningTimeFundRowData<RowDataT>>;
  public data$: Observable<RowDataT>;

  constructor(protected readonly planningTimeFundRowsService: PlanningTimeFundRowsService) {}

  public ngOnInit(): void {
    this.row$ = this.planningTimeFundRowsService.timeFundRowsMap$.pipe(
      map((planningRowsMap: Map<string, PlanningTimeFundRowData<RowDataT>>) => planningRowsMap.get(this.rowId)),
      shareReplay(1)
    );

    this.data$ = this.row$.pipe(
      filter((row: PlanningTimeFundRowData<RowDataT>) => !isNullOrUndefined(row)),
      map((row: PlanningTimeFundRowData<RowDataT>) => row.data)
    );
  }
}
