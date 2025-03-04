import { Injectable } from '@angular/core';
import { StoreMultiResolver, StoreResolver } from '@app/declarations/classes/abstract';
import { CurrentRoleStoreResolver } from '@app/declarations/classes/store-resolvers';

@Injectable({ providedIn: 'root' })
export class CurerntRoleResolver extends StoreMultiResolver {
  public getResolvers(): StoreResolver[] {
    return [new CurrentRoleStoreResolver(this.store)];
  }
}
