import { Injectable } from '@angular/core';
import { CounterPartModel } from '@app/declarations';
import { pullAllWith } from 'lodash';
import { BehaviorSubject, Observable } from 'rxjs';
import { map } from 'rxjs/operators';

@Injectable()
export class CounterPartiesSelectorService {
  public selectedElements$: BehaviorSubject<CounterPartModel[]> = new BehaviorSubject([]);

  public selectedElementIds$: Observable<string[]> = this.selectedElements$.pipe(
    map(elements => elements.map(element => element.id))
  );

  public setup(elements: CounterPartModel[]): void {
    this.selectedElements$.next(elements);
  }

  public addElement(element: CounterPartModel): void {
    const newState: CounterPartModel[] = [...this.selectedElements$.value, element];
    this.selectedElements$.next(newState);
  }

  public removeElement(element: CounterPartModel): void {
    const newState: CounterPartModel[] = pullAllWith(this.selectedElements$.value, [element], (a, b) => a.id === b.id);
    this.selectedElements$.next(newState);
  }

  public toggleElement(element: CounterPartModel): void {
    const mustRemoveElement: boolean =
      this.selectedElements$.value.findIndex(iterElement => iterElement.id === element.id) !== -1;
    if (mustRemoveElement) {
      this.removeElement(element);
      return;
    }

    this.addElement(element);
  }
}
