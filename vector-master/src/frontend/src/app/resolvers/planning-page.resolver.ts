import { Injectable } from '@angular/core';
import { StoreMultiResolver, StoreResolver } from '@app/declarations/classes/abstract';
import {
  MarksTreeStoreResolver,
  PlanningFilterStoreResolver,
  ServiceTasksStoreResolver,
  TeamsStoreResolver,
  UserSettingsStoreResolver,
  UsersStoreResolver
} from '@app/declarations/classes/store-resolvers';

@Injectable({ providedIn: 'root' })
export class PlanningPageResolver extends StoreMultiResolver {
  public getResolvers(): StoreResolver[] {
    return [
      new UsersStoreResolver(this.store),
      new TeamsStoreResolver(this.store),
      new UserSettingsStoreResolver(this.store),
      new MarksTreeStoreResolver(this.store),
      new PlanningFilterStoreResolver(this.store),
      new ServiceTasksStoreResolver(this.store)
    ];
  }
}
