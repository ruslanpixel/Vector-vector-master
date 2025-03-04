import { Injectable } from '@angular/core';
import { StoreMultiResolver, StoreResolver } from '@app/declarations/classes/abstract';
import { CurrentMarkStoreResolver } from '@app/declarations/classes/store-resolvers';

@Injectable({ providedIn: 'root' })
export class MarkPageResolver extends StoreMultiResolver {
  public getResolvers(): StoreResolver[] {
    return [new CurrentMarkStoreResolver(this.store)];
  }
}
