import { AsyncPipe } from '@angular/common';
import { Pipe, PipeTransform } from '@angular/core';
import { TeamShortModel } from '@app/declarations';
import { isNullOrUndefined } from '@app/functions';
import { getTeamTextRepresentation } from '@app/functions/get-team-text-representation.function';
import { TeamsState } from '@app/stores';
import { Store } from '@ngxs/store';
import { Observable } from 'rxjs';

@Pipe({
  name: 'teamAsync'
})
export class TeamAsyncPipe implements PipeTransform {
  constructor(private readonly store: Store, private readonly asyncPipe: AsyncPipe) {}
  public transform(teamId: string): string {
    if (isNullOrUndefined(teamId)) {
      return '';
    }
    const team$: Observable<TeamShortModel> = this.store.select(TeamsState.getById(teamId));
    return getTeamTextRepresentation(this.asyncPipe.transform(team$));
  }
}
