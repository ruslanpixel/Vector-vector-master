import { TeamShortModel } from './team-short.model';
import { WorkingGroupByTeamsStageMarkModel } from './working-group-by-teams-stage-mark.model';

export interface WorkingGroupTeamModel {
  team: TeamShortModel;
  stageMarks: WorkingGroupByTeamsStageMarkModel[];
}
