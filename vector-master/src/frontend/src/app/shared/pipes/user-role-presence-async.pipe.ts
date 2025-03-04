import { AsyncPipe } from '@angular/common';
import { Pipe, PipeTransform } from '@angular/core';
import { UserShortModel } from '@app/declarations';
import { checkRolePresence } from '@app/functions';
import { UsersState } from '@app/stores/users/users.state';
import { Store } from '@ngxs/store';
import { Observable } from 'rxjs';

@Pipe({
  name: 'userRolePresenceAsync'
})
export class UserRolePresenceAsyncPipe implements PipeTransform {
  constructor(private readonly store: Store, private readonly asyncPipe: AsyncPipe) {}
  public transform(userId: string): boolean {
    const user$: Observable<UserShortModel> = this.store.select(UsersState.getById(userId));
    return checkRolePresence(this.asyncPipe.transform(user$));
  }
}
