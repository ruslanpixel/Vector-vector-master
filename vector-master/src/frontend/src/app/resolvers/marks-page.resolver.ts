import { Injectable } from '@angular/core';
import { StoreMultiResolver, StoreResolver } from '@app/declarations/classes/abstract';
import { MarksTreeStoreResolver, TeamsStoreResolver } from '@app/declarations/classes/store-resolvers';

@Injectable({ providedIn: 'root' })
export class MarksPageResolver extends StoreMultiResolver {
  public getResolvers(): StoreResolver[] {
    return [new MarksTreeStoreResolver(this.store), new TeamsStoreResolver(this.store)];
  }
}
