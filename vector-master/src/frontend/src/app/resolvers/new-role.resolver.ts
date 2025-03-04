import { Injectable } from '@angular/core';
import { StoreMultiResolver, StoreResolver } from '@app/declarations/classes/abstract';
import { NewRoleStoreResolver } from '@app/declarations/classes/store-resolvers';

@Injectable({ providedIn: 'root' })
export class NewRoleResolver extends StoreMultiResolver {
  public getResolvers(): StoreResolver[] {
    return [new NewRoleStoreResolver(this.store)];
  }
}
