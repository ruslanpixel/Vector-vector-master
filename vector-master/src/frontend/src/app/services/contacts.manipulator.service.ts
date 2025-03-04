import { Injectable, OnDestroy } from '@angular/core';
import { ContactModel } from '@app/declarations';
import { requestWrapper } from '@app/functions/rxjs-operators/request-wrapper';
import { ContactsStorageService, StorageContract } from '@app/services/contacts.storage.service';
import { ContactsRequestsService } from '@app/services/requests/contacts-requests.service';
import { Guid } from 'guid-typescript';
import { BehaviorSubject, Observable, of, Subject } from 'rxjs';
import {
  catchError,
  first,
  map,
  mapTo,
  repeatWhen,
  shareReplay,
  switchMap,
  switchMapTo,
  takeUntil,
  tap
} from 'rxjs/operators';

@Injectable({
  providedIn: 'root'
})
export class ContactsManipulatorService implements OnDestroy {
  private readonly unsubscribe$: Subject<void> = new Subject();
  private readonly refreshSignal$: Subject<void> = new Subject();

  public readonly data$: Observable<StorageContract[]>;
  public readonly empty$: Observable<boolean>;
  public readonly loading$: BehaviorSubject<boolean>;

  constructor(
    private readonly contactsRequestsService: ContactsRequestsService,
    private readonly contactsStorageService: ContactsStorageService
  ) {
    this.loading$ = new BehaviorSubject(true);

    const refreshStorage$: Observable<StorageContract[]> = requestWrapper(this.contactsRequestsService.getAll()).pipe(
      tap(() => this.loading$.next(true)),
      map(backendElements => {
        return backendElements.map(element => ({
          ...element,
          isLoading: false
        }));
      }),
      tap(frontendStorageElements => {
        setTimeout(() => {
          this.contactsStorageService.refresh(frontendStorageElements);
          this.loading$.next(false);
        });
      })
    );

    this.data$ = of(void 0).pipe(
      takeUntil(this.unsubscribe$),
      repeatWhen(() => this.refreshSignal$),
      switchMapTo(refreshStorage$),
      switchMapTo(this.contactsStorageService.data$),
      shareReplay(1)
    );

    this.empty$ = this.data$.pipe(map(result => result.length === 0));
  }

  public addElement(element: ContactModel): Observable<ContactModel> {
    const fakeId: string = Guid.create().toString();
    this.contactsStorageService.addElement({
      ...element,
      id: fakeId,
      isLoading: true
    });

    return this.contactsRequestsService.post(element).pipe(
      tap(backendElement =>
        this.contactsStorageService.editElement(fakeId, {
          ...backendElement,
          isLoading: false
        })
      ),
      catchError(err => {
        this.contactsStorageService.removeElement(fakeId);
        throw err;
      })
    );
  }

  public editElement(id: string, change: ContactModel): Observable<void> {
    const action$: Observable<any> = this.contactsStorageService.getElementById(id).pipe(
      switchMap(element => {
        this.contactsStorageService.editElement(id, {
          ...change,
          isLoading: false
        });
        return this.contactsRequestsService.put(id, change).pipe(
          catchError(err => {
            this.contactsStorageService.editElement(id, element);
            return err;
          })
        );
      }),
      mapTo(void 0)
    );

    return this.data$.pipe(
      first(),
      switchMap(() => action$)
    );
  }

  public removeElement(id: string): Observable<void> {
    this.contactsStorageService.removeElement(id);
    return this.contactsRequestsService.delete(id).pipe(
      mapTo(void 0),
      catchError(err => {
        this.refreshSignal$.next();
        return err;
      })
    );
  }

  public ngOnDestroy(): void {
    this.unsubscribe$.next();
    this.unsubscribe$.complete();
  }
}
