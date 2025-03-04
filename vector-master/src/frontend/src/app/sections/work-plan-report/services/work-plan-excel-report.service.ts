import { Injectable } from '@angular/core';
import { Duration, PlanningReportFilterModel, ReportService } from '@app/declarations';
import { PlanningReportRequestsService, SelectedTimePeriodService } from '@app/services';
import { Observable } from 'rxjs';
import { switchMap, take } from 'rxjs/operators';

import { WorkPlanColumnsService } from './work-plan-columns.service';

@Injectable()
/** @deprecated remove with old work plan*/
export class WorkPlanExcelReportService implements ReportService {
  constructor(
    private readonly planningReportRequestsService: PlanningReportRequestsService,
    private readonly selectedTimePeriodService: SelectedTimePeriodService,
    private readonly workPlanColumnsService: WorkPlanColumnsService
  ) {}

  public getFile(): Observable<File> {
    return this.selectedTimePeriodService.timePeriod$.pipe(
      take(1),
      switchMap((duration: Duration) => {
        const projectIds: string[] = [
          ...this.workPlanColumnsService.projectNameColumn.filteredItems.values(),
          ...this.workPlanColumnsService.projectColumn.filteredItems.values()
        ];
        const taskStatusIds: string[] = Array.from(
          this.workPlanColumnsService.userTaskStatusColumn.filteredItems.values()
        );
        const stageIds: string[] = Array.from(this.workPlanColumnsService.stageColumn.filteredItems.values());
        const stageMarkIds: string[] = Array.from(this.workPlanColumnsService.markColumn.filteredItems.values());
        const taskIds: string[] = Array.from(this.workPlanColumnsService.taskColumn.filteredItems.values());
        const userIds: string[] = Array.from(this.workPlanColumnsService.employeeColumn.filteredItems.values());
        const teamIds: string[] = Array.from(this.workPlanColumnsService.teamsColumn.filteredItems.values());

        const filter: PlanningReportFilterModel = {
          projectIds: WorkPlanExcelReportService.formatFiterPropertyValue(projectIds),
          taskStatusIds: WorkPlanExcelReportService.formatFiterPropertyValue(taskStatusIds),
          stageIds: WorkPlanExcelReportService.formatFiterPropertyValue(stageIds),
          stageMarkIds: WorkPlanExcelReportService.formatFiterPropertyValue(stageMarkIds),
          taskIds: WorkPlanExcelReportService.formatFiterPropertyValue(taskIds),
          userIds: WorkPlanExcelReportService.formatFiterPropertyValue(userIds),
          teamIds: WorkPlanExcelReportService.formatFiterPropertyValue(teamIds)
        };
        return this.planningReportRequestsService.getExcelReport(duration, filter);
      })
    );
  }

  private static formatFiterPropertyValue(filterPropertyValue: string[]): string[] | null {
    return filterPropertyValue.length === 0 ? null : filterPropertyValue;
  }
}
