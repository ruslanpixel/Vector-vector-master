import { ChangeDetectionStrategy, Component, OnDestroy } from '@angular/core';
import { MatDialog } from '@angular/material/dialog';
import { ContactModel, CounterPartModel } from '@app/declarations/models';
import { DeleteConfirmComponent } from '@app/dialogs';
import { AddContactComponent } from '@app/dialogs/add-contact/add-contact.component';
import { getMultiwordExp } from '@app/functions/get-multiword-exp.function';
import { isNullOrUndefined } from '@app/functions/is-null-or-undefined.function';
import { notNil } from '@app/functions/rxjs-operators/not-nil';
import { AlertService, ContactsManipulatorService, StorageContract } from '@app/services';
import { CounterpartiesState } from '@app/stores';
import { Store } from '@ngxs/store';
import { isNil } from 'lodash';
import { BehaviorSubject, combineLatest, from, Observable, Subject } from 'rxjs';
import { filter, first, map, startWith, switchMap, takeUntil, toArray } from 'rxjs/operators';

interface CounterpartyListItem {
  id: string;
  name: string;
}

@Component({
  selector: 'app-directories-contacts-page',
  templateUrl: './directories-contacts-page.component.html',
  styleUrls: ['./directories-contacts-page.component.scss'],
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class DirectoriesContactsPageComponent implements OnDestroy {
  private readonly unsubscribe$: Subject<void> = new Subject<void>();
  public readonly selectedCounterpartyId$: BehaviorSubject<string | null> = new BehaviorSubject(null);

  public readonly filter$: BehaviorSubject<string> = new BehaviorSubject<string>('');

  public readonly counterparties$: Observable<CounterpartyListItem[]>;

  public readonly contacts$: Observable<StorageContract[]>;
  public readonly contactsLoading$: Observable<boolean>;
  public readonly contactsEmpty$: Observable<boolean>;
  public readonly contactsNotSelected$: Observable<boolean>;

  constructor(
    private readonly store: Store,
    private readonly contactsManipulatorService: ContactsManipulatorService,
    private readonly dialog: MatDialog,
    private readonly alertService: AlertService
  ) {
    const counterParties: Observable<CounterpartyListItem[]> = this.store.selectOnce(CounterpartiesState).pipe(
      takeUntil(this.unsubscribe$),
      notNil(),
      switchMap((counterparties: CounterPartModel[]) => from(counterparties)),
      map((counterparty: CounterPartModel) => {
        const counterpartyName: string = !isNullOrUndefined(counterparty.fullName)
          ? counterparty.fullName
          : counterparty.description;
        return {
          id: counterparty.id,
          name: Object.is(counterpartyName.length, 0) ? 'Нет данных' : counterpartyName
        };
      }),
      toArray()
    );

    this.counterparties$ = combineLatest([this.filter$, counterParties]).pipe(
      takeUntil(this.unsubscribe$),
      map(([filterValue, elements]) => {
        const searchFilterDataExp: string = getMultiwordExp(filterValue);
        const regexp: RegExp = new RegExp(searchFilterDataExp, 'gui');
        return elements.filter(element => {
          return element.name.match(regexp) !== null;
        });
      })
    );

    this.contacts$ = combineLatest([this.contactsManipulatorService.data$, this.selectedCounterpartyId$]).pipe(
      takeUntil(this.unsubscribe$),
      filter(([_, id]) => !isNil(id)),
      map(([contacts, selectedId]) => contacts.filter(contact => contact.counterpartyId === selectedId))
    );

    this.contactsLoading$ = this.contactsManipulatorService.loading$.pipe(takeUntil(this.unsubscribe$));

    this.contactsNotSelected$ = this.selectedCounterpartyId$.pipe(
      takeUntil(this.unsubscribe$),
      map(id => isNil(id))
    );

    this.contactsEmpty$ = this.contacts$.pipe(
      takeUntil(this.unsubscribe$),
      map(selected => selected.length === 0),
      startWith(false)
    );
  }

  public ngOnDestroy(): void {
    this.unsubscribe$.next();
    this.unsubscribe$.complete();
  }

  public applyFilter(value: string): void {
    this.filter$.next(value);
  }

  public selectCounterparty(id: string): void {
    this.selectedCounterpartyId$.next(id);
  }

  public isCounterpartySelected(id: string): Observable<boolean> {
    return this.selectedCounterpartyId$.pipe(
      first(),
      map(selectedId => selectedId === id)
    );
  }

  public addContact(): void {
    this.selectedCounterpartyId$
      .pipe(
        takeUntil(this.unsubscribe$),
        first(),
        map(counterpartyId => ({ counterpartyId })),
        map(data => this.dialog.open(AddContactComponent, { data })),
        switchMap(dialog => dialog.afterClosed()),
        notNil(),
        switchMap(
          (model): Observable<ContactModel> => this.contactsManipulatorService.addElement(model as ContactModel)
        )
      )
      .subscribe({
        error: (): void => this.showErrorAlert()
      });
  }

  public editContact(contact: ContactModel): void {
    this.dialog
      .open(AddContactComponent, { data: contact })
      .afterClosed()
      .pipe(
        takeUntil(this.unsubscribe$),
        notNil(),
        switchMap(model => this.contactsManipulatorService.editElement(model.id, model))
      )
      .subscribe({
        error: (): void => this.showErrorAlert()
      });
  }

  public removeContact(id: string): void {
    this.dialog
      .open(DeleteConfirmComponent)
      .afterClosed()
      .pipe(
        takeUntil(this.unsubscribe$),
        filter(mustDelete => mustDelete),
        switchMap(() => this.contactsManipulatorService.removeElement(id))
      )
      .subscribe({
        error: (): void => this.showErrorAlert()
      });
  }

  private showErrorAlert(): void {
    this.alertService.error('Произошла ошибка');
  }
}
