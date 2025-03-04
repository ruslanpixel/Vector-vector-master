import { Injectable, InjectionToken, OnDestroy } from '@angular/core';
import { pullAllWith } from 'lodash';
import { BehaviorSubject, Observable, Subject } from 'rxjs';
import { map, shareReplay, takeUntil } from 'rxjs/operators';

export const injectionToken: InjectionToken<string> = new InjectionToken('SelectorService');

export interface BackendItemModel {
  id: string;
}

@Injectable()
export class SelectorService<T extends BackendItemModel> implements OnDestroy {
  private readonly unsubscribe$: Subject<void> = new Subject();

  public selectedElements$: BehaviorSubject<T[]> = new BehaviorSubject([]);

  public selectedElementIds$: Observable<string[]> = this.selectedElements$.pipe(
    takeUntil(this.unsubscribe$),
    map(elements => elements.map(element => element.id)),
    shareReplay(1)
  );

  public setup(elements: T[]): void {
    this.selectedElements$.next(elements);
  }

  public addElement(element: T): void {
    const newState: T[] = [...this.selectedElements$.value, element];
    this.selectedElements$.next(newState);
  }

  public removeElement(element: T): void {
    const newState: T[] = pullAllWith(this.selectedElements$.value, [element], (a, b) => a.id === b.id);
    this.selectedElements$.next(newState);
  }

  public toggleElement(element: T): void {
    const mustRemoveElement: boolean =
      this.selectedElements$.value.findIndex(iterElement => iterElement.id === element.id) !== -1;
    if (mustRemoveElement) {
      this.removeElement(element);
      return;
    }

    this.addElement(element);
  }

  public ngOnDestroy(): void {
    this.unsubscribe$.next();
    this.unsubscribe$.complete();
  }
}
