import { Injectable } from '@angular/core';
import { StoreMultiResolver, StoreResolver } from '@app/declarations/classes/abstract';
import { ServiceTasksStoreResolver } from '@app/declarations/classes/store-resolvers';

@Injectable({ providedIn: 'root' })
export class AdminPanelServiceTasksPageResolver extends StoreMultiResolver {
  public getResolvers(): StoreResolver[] {
    return [new ServiceTasksStoreResolver(this.store)];
  }
}
