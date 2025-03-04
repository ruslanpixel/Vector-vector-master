import { Injectable } from '@angular/core';
import { getMultiwordExp } from '@app/functions/get-multiword-exp.function';
import { BehaviorSubject } from 'rxjs';

@Injectable()
export class AnalyticsFilterDataService {
  public readonly searchValue$: BehaviorSubject<string> = new BehaviorSubject<string>('');
  public filterData<T>(originalData: T[], searchValue: string, key: keyof T): T[] {
    const newData: T[] = originalData.map(data => ({ ...data }));

    const searchRegExp: RegExp = new RegExp(getMultiwordExp(searchValue.toLocaleLowerCase()), 'guim');
    const searchValueIsEmpty: boolean = searchValue === '';

    const foundRows: () => T[] = (): T[] =>
      newData.filter(data => data[key].toString().toLocaleLowerCase().match(searchRegExp));
    return searchValueIsEmpty ? newData : foundRows();
  }
}
