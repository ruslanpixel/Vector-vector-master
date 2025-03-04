import { Injectable, OnDestroy } from '@angular/core';
import { ContactModel } from '@app/declarations';
import { from, Observable, Subject } from 'rxjs';
import { multiScan } from 'rxjs-multi-scan';
import { first, shareReplay, switchMap, takeUntil } from 'rxjs/operators';

export interface StorageContract extends ContactModel {
  isLoading: boolean;
}

type StorageType = StorageContract;

export interface ChangeAction {
  id: string;
  change: StorageType;
}

@Injectable({
  providedIn: 'root'
})
export class ContactsStorageService implements OnDestroy {
  private readonly unsubscribe$: Subject<void> = new Subject();
  private readonly refresh$: Subject<StorageType[]> = new Subject();
  private readonly add$: Subject<StorageType> = new Subject();
  private readonly edit$: Subject<ChangeAction> = new Subject();
  private readonly remove$: Subject<string> = new Subject();

  public readonly data$: Observable<StorageType[]>;

  constructor() {
    this.data$ = multiScan(
      this.refresh$,
      (_, action) => action,
      this.add$,
      (store, action) => [...store, action],
      this.edit$,
      (store, action) =>
        store.map(element => {
          const hasMatch: boolean = element.id === action.id;
          return hasMatch ? action.change : element;
        }),
      this.remove$,
      (store, action) => store.filter(element => element.id !== action),
      []
    ).pipe(takeUntil(this.unsubscribe$), shareReplay(1));
  }

  public refresh(elements: StorageType[]): void {
    this.refresh$.next(elements);
  }

  public addElement(element: StorageType): void {
    this.add$.next(element);
  }

  public editElement(id: string, change: StorageType): void {
    this.edit$.next({
      id,
      change
    });
  }

  public removeElement(id: string): void {
    this.remove$.next(id);
  }

  public getElementById(id: string): Observable<StorageType> {
    return this.data$.pipe(
      first(),
      switchMap(elements => from(elements)),
      first(element => element.id === id)
    );
  }

  public ngOnDestroy(): void {
    this.unsubscribe$.next();
    this.unsubscribe$.complete();
  }
}
