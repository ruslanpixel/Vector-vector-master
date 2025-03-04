import { Input, OnInit } from '@angular/core';
import { PlanningRowData, PlanningTimeRow } from '@app/declarations/interfaces';
import { PlanningRowsService } from '@app/sections/planning-page/services/planning-rows.service';
import { PlanningTimeService } from '@app/sections/planning-page/services/planning-time.service';
import { Observable } from 'rxjs';
import { map, shareReplay } from 'rxjs/operators';

export abstract class PlanningLegendCellBase<RowDataT> implements OnInit {
  @Input() public rowId: string;

  public row$: Observable<PlanningRowData<RowDataT>>;

  public timeRow$: Observable<PlanningTimeRow>;

  constructor(
    protected readonly planningRowsService: PlanningRowsService,
    private readonly planningTimeService: PlanningTimeService
  ) {}

  public ngOnInit(): void {
    this.row$ = this.planningRowsService.planningRowsMap$.pipe(
      map((planningRowsMap: Map<string, PlanningRowData<RowDataT>>) => planningRowsMap.get(this.rowId)),
      shareReplay(1)
    );

    this.timeRow$ = this.planningTimeService.highlightedTimeRows$.pipe(
      map((planningRowsMap: Map<string, PlanningTimeRow>) => planningRowsMap.get(this.rowId)),
      shareReplay(1)
    );
  }
}
