import { Injectable } from '@angular/core';
import { StoreMultiResolver, StoreResolver } from '@app/declarations/classes/abstract';
import { TeamsStoreResolver, UsersStoreResolver } from '@app/declarations/classes/store-resolvers';

@Injectable({ providedIn: 'root' })
export class WorkPlanReportPageResolver extends StoreMultiResolver {
  public getResolvers(): StoreResolver[] {
    return [new UsersStoreResolver(this.store), new TeamsStoreResolver(this.store)];
  }
}
