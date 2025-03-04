import { TaskStatus } from '@app/declarations/enums';
import { Duration } from '@app/declarations/interfaces';
import { PlanningFilterModel } from '@app/declarations/models';
import { isNullOrUndefined } from '@app/functions';
import { addMonths, endOfToday, startOfToday } from 'date-fns';

export class PlanningFilterDto implements PlanningFilterModel {
  public duration: Duration = {
    start: startOfToday(),
    end: addMonths(endOfToday(), 1)
  };

  public projectIds: string[] = null;
  public stageIds: string[] = null;
  public markIds: string[] = null;
  public userIds: string[] = null;
  public taskStatuses: TaskStatus[] = null;
  public onlyWithDatesInNewStatusCount: boolean = false;

  constructor(planningFilter: Partial<PlanningFilterModel> = null) {
    if (isNullOrUndefined(planningFilter)) {
      return;
    }
    this.duration = planningFilter.duration;
    this.projectIds = planningFilter.projectIds?.length === 0 ? null : planningFilter.projectIds;
    this.stageIds = planningFilter.stageIds?.length === 0 ? null : planningFilter.stageIds;
    this.markIds = planningFilter.markIds?.length === 0 ? null : planningFilter.markIds;
    this.userIds = planningFilter.userIds?.length === 0 ? null : planningFilter.userIds;
    this.taskStatuses = planningFilter.taskStatuses?.length === 0 ? null : planningFilter.taskStatuses;
    this.onlyWithDatesInNewStatusCount = isNullOrUndefined(planningFilter.onlyWithDatesInNewStatusCount)
      ? false
      : planningFilter.onlyWithDatesInNewStatusCount;
  }
}
