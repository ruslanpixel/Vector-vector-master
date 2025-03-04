import { Component, EventEmitter, Inject, Input, Output } from '@angular/core';
import { ContactModel } from '@app/declarations/models/contact.model';
import { stringFilterPredicate } from '@app/functions/string-filter-predicate.function';
import { ContactsManipulatorService } from '@app/services/contacts.manipulator.service';
import { injectionToken, SelectorService } from '@app/services/selector.service';
import { BehaviorSubject, combineLatest, Observable } from 'rxjs';
import { map } from 'rxjs/operators';

@Component({
  selector: 'app-contacts-selector-dropdown',
  templateUrl: './contacts-selector-dropdown.component.html',
  styleUrls: ['./contacts-selector-dropdown.component.scss']
})
export class ContactsSelectorDropdownComponent {
  private readonly counterPartyId$: BehaviorSubject<string> = new BehaviorSubject('');

  public readonly filter$: BehaviorSubject<string> = new BehaviorSubject<string>('');
  public readonly items$: Observable<ContactModel[]>;

  @Input()
  public multiple: boolean;

  @Input()
  public set counterPartyId(value: string) {
    this.counterPartyId$.next(value);
  }

  @Output()
  public newContact: EventEmitter<void> = new EventEmitter();

  constructor(
    @Inject(injectionToken)
    public readonly sandbox: SelectorService<ContactModel>,
    private readonly storage: ContactsManipulatorService
  ) {
    const filterMapper: (data: ContactModel[], filterValue: string, counterPartyId: string) => ContactModel[] = (
      data: ContactModel[],
      filterValue: string,
      counterPartyId: string
    ): ContactModel[] =>
      data.filter(
        item =>
          item.counterpartyId === counterPartyId &&
          (stringFilterPredicate(filterValue, item.fullName) || stringFilterPredicate(filterValue, item.position))
      );

    this.items$ = combineLatest([this.storage.data$, this.filter$, this.counterPartyId$]).pipe(
      map(([data, filter, counterPartyId]) => filterMapper(data, filter, counterPartyId))
    );
  }

  public isSelected(id: string): Observable<boolean> {
    return this.sandbox.selectedElementIds$.pipe(map(selectedItems => selectedItems.includes(id)));
  }

  public setFilter(value: string): void {
    this.filter$.next(value);
  }

  public select(element: ContactModel): void {
    if (this.multiple) {
      this.sandbox.toggleElement(element);
    } else {
      this.sandbox.setup([element]);
    }
  }

  public trackByFn(_: number, model: ContactModel): string {
    return model.id;
  }
}
