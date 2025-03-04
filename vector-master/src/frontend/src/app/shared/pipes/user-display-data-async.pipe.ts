import { AsyncPipe } from '@angular/common';
import { Pipe, PipeTransform } from '@angular/core';
import { UserDisplayDataInterface, UserShortModel } from '@app/declarations';
import { getUserDisplayData } from '@app/functions';
import { UsersState } from '@app/stores';
import { Store } from '@ngxs/store';
import { Observable } from 'rxjs';

@Pipe({
  name: 'userDisplayDataAsync'
})
export class UserDisplayDataAsyncPipe implements PipeTransform {
  constructor(private readonly store: Store, private readonly asyncPipe: AsyncPipe) {}
  public transform(userId: string): UserDisplayDataInterface {
    const user$: Observable<UserShortModel> = this.store.select(UsersState.getById(userId));
    return getUserDisplayData(this.asyncPipe.transform(user$));
  }
}
