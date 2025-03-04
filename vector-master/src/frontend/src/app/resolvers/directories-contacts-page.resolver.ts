import { Injectable } from '@angular/core';
import { StoreMultiResolver, StoreResolver } from '@app/declarations/classes/abstract';
import { CounterpartiesStoreResolver } from '@app/declarations/classes/store-resolvers';

@Injectable({ providedIn: 'root' })
export class DirectoriesContactsPageResolver extends StoreMultiResolver {
  public getResolvers(): StoreResolver[] {
    return [new CounterpartiesStoreResolver(this.store)];
  }
}
