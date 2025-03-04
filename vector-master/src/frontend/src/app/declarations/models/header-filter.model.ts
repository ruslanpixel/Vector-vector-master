import { ValuePair } from '@app/declarations';
import { Observable } from 'rxjs';

/** @deprecated remove with old project pages */
export interface HeaderFilterModel {
  values: Observable<ValuePair[]>;
  selected: Observable<Set<string>>;
}
