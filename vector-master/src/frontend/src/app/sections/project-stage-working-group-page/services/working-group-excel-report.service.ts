import { Injectable } from '@angular/core';
import { ReportService, StageModel, WorkingGroupFilterModel } from '@app/declarations';
import { StagesRequestsService, WorkingGroupDataService } from '@app/services';
import { CurrentStageState } from '@app/stores';
import { Store } from '@ngxs/store';
import { forkJoin, Observable } from 'rxjs';
import { switchMap, take } from 'rxjs/operators';

@Injectable()
export class WorkingGroupExcelReportService implements ReportService {
  constructor(
    private readonly stagesRequestsService: StagesRequestsService,
    private readonly workingGroupDataService: WorkingGroupDataService,
    private readonly store: Store
  ) {}

  public getFile(): Observable<File> {
    return forkJoin([
      this.store.selectOnce(CurrentStageState),
      this.workingGroupDataService.filterMarksValues$.pipe(take(1)),
      this.workingGroupDataService.filterTeamsValues$.pipe(take(1))
    ]).pipe(
      switchMap(([stage, stageMarksIds, filterTeamIds]: [StageModel, Set<string>, Set<string>]) => {
        const stageMarkIds: string[] = Array.from(stageMarksIds.values());
        const teamIds: string[] = Array.from(filterTeamIds.values());

        const filter: WorkingGroupFilterModel = {
          stageMarkIds: WorkingGroupExcelReportService.formatFiterPropertyValue(stageMarkIds),
          teamIds: WorkingGroupExcelReportService.formatFiterPropertyValue(teamIds)
        };
        return this.stagesRequestsService.getWorkingGroupByMarksExcelReport(stage.id, filter);
      })
    );
  }

  private static formatFiterPropertyValue(filterPropertyValue: string[]): string[] | null {
    return filterPropertyValue.length === 0 ? null : filterPropertyValue;
  }
}
