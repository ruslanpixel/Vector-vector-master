export interface PlanningReportFilterModel {
  projectIds: string[];
  stageIds: string[];
  stageMarkIds: string[];
  taskIds: string[];

  /** @deprecated remove with old work plan */
  taskStatusIds: string[];

  userIds: string[];
  teamIds: string[];
}
