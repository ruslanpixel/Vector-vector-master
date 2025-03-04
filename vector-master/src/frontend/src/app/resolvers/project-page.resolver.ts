import { Injectable } from '@angular/core';
import { StoreMultiResolver, StoreResolver } from '@app/declarations/classes/abstract';
import {
  CounterpartiesStoreResolver,
  CurrentProjectStoreResolver,
  TeamsStoreResolver,
  UsersStoreResolver
} from '@app/declarations/classes/store-resolvers';

@Injectable({ providedIn: 'root' })
export class ProjectPageResolver extends StoreMultiResolver {
  public getResolvers(): StoreResolver[] {
    return [
      new CurrentProjectStoreResolver(this.store, this.layoutErrorsService),
      new UsersStoreResolver(this.store),
      new TeamsStoreResolver(this.store),
      new CounterpartiesStoreResolver(this.store)
    ];
  }
}
