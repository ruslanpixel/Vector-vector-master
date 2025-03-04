import { Component, Inject, Input, OnDestroy, ViewChild } from '@angular/core';
import { ControlValueAccessor, NG_VALUE_ACCESSOR } from '@angular/forms';
import { MatChipList } from '@angular/material/chips';
import { ContactModel } from '@app/declarations/models/contact.model';
import { isNull, isNullOrUndefined } from '@app/functions';
import { ContactsManipulatorService } from '@app/services/contacts.manipulator.service';
import { StorageContract } from '@app/services/contacts.storage.service';
import { injectionToken, SelectorService } from '@app/services/selector.service';
import { Observable, Subject } from 'rxjs';
import { map, takeUntil, tap, withLatestFrom } from 'rxjs/operators';

export function providerFactory(): SelectorService<ContactModel> {
  return new SelectorService<ContactModel>();
}

@Component({
  selector: 'app-contacts-selector',
  templateUrl: './contacts-selector.component.html',
  styleUrls: ['./contacts-selector.component.scss'],
  providers: [
    {
      provide: NG_VALUE_ACCESSOR,
      useExisting: ContactsSelectorComponent,
      multi: true
    },
    {
      provide: injectionToken,
      useFactory: providerFactory
    }
  ]
})
export class ContactsSelectorComponent implements ControlValueAccessor, OnDestroy {
  private readonly unsubscribe$: Subject<void> = new Subject();
  private onChanges: Function;

  @ViewChild(MatChipList, { static: true })
  private readonly chipSelector: MatChipList;

  @Input()
  public multiple: boolean = true;

  @Input()
  public label: string = '';

  @Input()
  public counterPartyId: string;

  public canOpenDropdown: boolean = true;
  public dropdownOpened: boolean = false;
  public addFormOpened: boolean = false;

  public selectedElements$: Observable<ContactModel[]>;

  public selectedContact: ContactModel | null = null;
  public contactToEdit: ContactModel | null = null;

  constructor(
    @Inject(injectionToken) private readonly sandbox: SelectorService<ContactModel>,
    private readonly contactsManipulatorService: ContactsManipulatorService
  ) {
    this.selectedElements$ = this.sandbox.selectedElements$;
    this.sandbox.selectedElements$.subscribe(elements => {
      this.notifyChanges(elements);
      if (!this.multiple) {
        this.hideDropdown();
      }
    });

    this.contactsManipulatorService.data$
      .pipe(
        takeUntil(this.unsubscribe$),
        withLatestFrom(this.sandbox.selectedElementIds$),
        tap(([contacts, selectedIds]) => {
          const newContacts: StorageContract[] = contacts.filter((contact: StorageContract) =>
            selectedIds.includes(contact.id)
          );
          this.sandbox.setup(newContacts);
        })
      )
      .subscribe();
  }

  public readonly comparator = (a: ContactModel, b: ContactModel): boolean => a.id === b.id;

  public ngOnDestroy(): void {
    this.unsubscribe$.next();
    this.unsubscribe$.complete();
  }

  public registerOnChange(fn: Function): void {
    this.onChanges = fn;
  }

  public registerOnTouched(fn: any): void {
    this.chipSelector.registerOnTouched(fn);
  }

  public setDisabledState(isDisabled: boolean): void {
    this.chipSelector.setDisabledState(isDisabled);
    this.canOpenDropdown = !isDisabled;
    if (isDisabled) {
      this.hideDropdown();
    }
  }

  public writeValue(obj: ContactModel | ContactModel[] | null): void {
    this.chipSelector.writeValue(obj);
    if (!isNull(obj)) {
      this.sandbox.setup(Array.isArray(obj) ? obj : [obj]);
    }
  }

  public hideDropdown(): void {
    this.dropdownOpened = false;
  }

  public toggleDropdown(): void {
    if (!this.canOpenDropdown && !this.dropdownOpened) {
      this.hideDropdown();
      return;
    }

    this.dropdownOpened = !this.dropdownOpened;
  }

  public hideAddForm(): void {
    this.addFormOpened = false;
    this.selectedContact = null;
    this.chipSelector.setDisabledState(false);
  }

  public removeElement(element: ContactModel): void {
    this.sandbox.removeElement(element);
    this.selectedContact = null;
  }

  public createNewContact(): void {
    this.hideDropdown();
    this.addFormOpened = true;
    this.contactToEdit = null;
    this.chipSelector.setDisabledState(true);
  }

  public startContactEditing(contact: ContactModel): void {
    this.hideDropdown();
    this.addFormOpened = true;
    this.contactToEdit = contact;
    this.chipSelector.setDisabledState(true);
  }

  public isHidden(): Observable<boolean> {
    return this.sandbox.selectedElements$.pipe(map(elements => elements.length > 0));
  }

  public processContact(contactModel: ContactModel): void {
    if (this.contactToEdit === null) {
      this.addContact(contactModel);
      return;
    }

    this.editContact(contactModel);
  }

  private notifyChanges(elements: ContactModel[]): void {
    if (isNullOrUndefined(this.onChanges)) {
      return;
    }

    if (this.multiple) {
      this.onChanges(elements);
      return;
    }

    if (elements.length === 0) {
      this.onChanges(null);
      return;
    }

    this.onChanges(elements[0]);
  }

  private editContact(contactModel: ContactModel): void {
    this.contactsManipulatorService
      .editElement(this.contactToEdit.id, {
        ...contactModel,
        counterpartyId: this.contactToEdit.counterpartyId,
        id: this.contactToEdit.id
      })
      .subscribe(() => this.hideAddForm());
  }

  private addContact(contactModel: ContactModel): void {
    this.contactsManipulatorService
      .addElement({
        ...contactModel,
        counterpartyId: this.counterPartyId
      })
      .subscribe({
        next: (backendContact: ContactModel): void => {
          if (this.multiple) {
            this.sandbox.addElement(backendContact);
            return;
          }

          this.sandbox.setup([backendContact]);
        },
        complete: (): void => this.hideAddForm()
      });
  }
}
