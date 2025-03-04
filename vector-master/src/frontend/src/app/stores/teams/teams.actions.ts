import { TeamShortModel } from '@app/declarations';

export namespace TeamsActions {
  export class GetAll {
    public static readonly type: string = '[Teams] Get All';
  }

  export class AddTeam {
    public static readonly type: string = '[Teams] Add Team';
    constructor(public team: TeamShortModel) {}
  }

  export class UpdateTeam {
    public static readonly type: string = '[Teams] Update Team';
    constructor(public team: TeamShortModel) {}
  }
}
