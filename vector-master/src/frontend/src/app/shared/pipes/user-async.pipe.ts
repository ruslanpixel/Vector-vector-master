import { AsyncPipe } from '@angular/common';
import { Pipe, PipeTransform } from '@angular/core';
import { UserShortModel } from '@app/declarations';
import { getUserTextRepresentation, isNullOrUndefined } from '@app/functions';
import { UsersState } from '@app/stores';
import { Store } from '@ngxs/store';
import { Observable } from 'rxjs';

@Pipe({
  name: 'userAsync'
})
export class UserAsyncPipe implements PipeTransform {
  constructor(private readonly store: Store, private readonly asyncPipe: AsyncPipe) {}
  public transform(userId: string): string {
    if (isNullOrUndefined(userId)) {
      return '';
    }
    const user$: Observable<UserShortModel> = this.store.select(UsersState.getById(userId));
    return getUserTextRepresentation(this.asyncPipe.transform(user$));
  }
}
