import { Injectable } from '@angular/core';
import { PlanningExcelReportMode, PlanningFilterModel, PlanningPageMode, ReportService } from '@app/declarations';
import { PlanningRequestsService } from '@app/services';
import { PlanningFilterState } from '@app/stores';
import { Store } from '@ngxs/store';
import { forkJoin, Observable } from 'rxjs';
import { switchMap, take } from 'rxjs/operators';

import { PlanningRowsService } from './planning-rows.service';

@Injectable()
export class PlanningExcelReportService implements ReportService {
  constructor(
    private readonly planningRequestsService: PlanningRequestsService,
    private readonly planningRowsService: PlanningRowsService,
    private readonly store: Store
  ) {}

  public getFile(): Observable<File> {
    return forkJoin([this.planningRowsService.mode$.pipe(take(1)), this.store.selectOnce(PlanningFilterState)]).pipe(
      switchMap(([mode, filter]: [PlanningPageMode, PlanningFilterModel]) => {
        const reportMode: PlanningExcelReportMode = PlanningExcelReportService.getReportMode(mode);
        return this.planningRequestsService.getExcelReport(reportMode, filter);
      })
    );
  }

  private static getReportMode(mode: PlanningPageMode): PlanningExcelReportMode {
    switch (mode) {
      case PlanningPageMode.Plan:
        return PlanningExcelReportMode.PlannedTime;
      case PlanningPageMode.Fact:
      default:
        return PlanningExcelReportMode.ActualTime;
    }
  }
}
