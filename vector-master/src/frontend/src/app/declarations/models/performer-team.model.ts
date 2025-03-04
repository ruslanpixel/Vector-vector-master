import { PerformerUserModel } from './performer-user.model';

export interface PerformerTeamModel {
  teamId: string;
  users: PerformerUserModel[];
}
