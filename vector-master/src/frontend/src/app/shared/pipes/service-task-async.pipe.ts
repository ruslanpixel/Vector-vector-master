import { AsyncPipe } from '@angular/common';
import { Pipe, PipeTransform } from '@angular/core';
import { ServiceTaskModel } from '@app/declarations';
import { isNullOrUndefined } from '@app/functions';
import { ServiceTasksState } from '@app/stores';
import { Store } from '@ngxs/store';
import { Observable } from 'rxjs';

@Pipe({
  name: 'serviceTaskAsync'
})
export class ServiceTaskAsyncPipe implements PipeTransform {
  constructor(private readonly store: Store, private readonly asyncPipe: AsyncPipe) {}
  public transform(serviceTaskId: string): ServiceTaskModel {
    if (isNullOrUndefined(serviceTaskId)) {
      return null;
    }
    const serviceTask$: Observable<ServiceTaskModel> = this.store.select(ServiceTasksState.getById(serviceTaskId));
    return this.asyncPipe.transform(serviceTask$);
  }
}
