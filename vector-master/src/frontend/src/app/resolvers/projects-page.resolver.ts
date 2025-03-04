import { Injectable } from '@angular/core';
import { StoreMultiResolver, StoreResolver } from '@app/declarations/classes/abstract';
import {
  CounterpartiesStoreResolver,
  RolesStoreResolver,
  TeamsStoreResolver,
  UsersStoreResolver
} from '@app/declarations/classes/store-resolvers';

@Injectable({ providedIn: 'root' })
export class ProjectsPageResolver extends StoreMultiResolver {
  public getResolvers(): StoreResolver[] {
    return [
      new RolesStoreResolver(this.store),
      new UsersStoreResolver(this.store),
      new TeamsStoreResolver(this.store),
      new CounterpartiesStoreResolver(this.store)
    ];
  }
}
