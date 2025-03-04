import { Injectable } from '@angular/core';
import { StoreMultiResolver, StoreResolver } from '@app/declarations/classes/abstract';
import { PermissionsStoreResolver } from '@app/declarations/classes/store-resolvers';

@Injectable({ providedIn: 'root' })
export class AdminPanelRolesPageResolver extends StoreMultiResolver {
  public getResolvers(): StoreResolver[] {
    return [new PermissionsStoreResolver(this.store)];
  }
}
