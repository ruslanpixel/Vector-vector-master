import { Injectable } from '@angular/core';
import { StoreMultiResolver, StoreResolver } from '@app/declarations/classes/abstract';
import { CurrentStageStoreResolver } from '@app/declarations/classes/store-resolvers';

@Injectable({ providedIn: 'root' })
export class ProjectStagePageResolver extends StoreMultiResolver {
  public getResolvers(): StoreResolver[] {
    return [new CurrentStageStoreResolver(this.store)];
  }
}
