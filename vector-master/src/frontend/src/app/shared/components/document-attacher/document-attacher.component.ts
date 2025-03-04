import { COMMA, ENTER } from '@angular/cdk/keycodes';
import { Component, forwardRef, Input } from '@angular/core';
import { ControlValueAccessor, FormControl, NG_VALUE_ACCESSOR } from '@angular/forms';
import { MatAutocompleteSelectedEvent } from '@angular/material/autocomplete';
import { DocumentInfoModel } from '@app/declarations';
import { isNullOrUndefined, stringFilterPredicate } from '@app/functions';
import { notNil } from '@app/functions/rxjs-operators/not-nil';
import { BehaviorSubject, combineLatest, Observable, Subject } from 'rxjs';
import { filter, first, map, startWith, takeUntil } from 'rxjs/operators';

type DocumentInfoModelCollection = Partial<DocumentInfoModel>[];
type OnChangeFunction = (selectedDocuments: DocumentInfoModelCollection) => void;

@Component({
  selector: 'app-document-attacher',
  templateUrl: './document-attacher.component.html',
  styleUrls: ['./document-attacher.component.scss'],
  providers: [
    {
      provide: NG_VALUE_ACCESSOR,
      useExisting: forwardRef(() => DocumentAttacherComponent),
      multi: true
    }
  ]
})
export class DocumentAttacherComponent implements ControlValueAccessor {
  public readonly separatorKeysCodes: number[] = [ENTER, COMMA];
  public readonly searchInput: FormControl = new FormControl('');
  public readonly filteredDocuments$: Observable<DocumentInfoModelCollection>;
  public readonly selectedDocuments$: Observable<DocumentInfoModelCollection>;

  @Input() public documents: DocumentInfoModelCollection;
  @Input() public placeholder: string = 'Добавить документы';

  private readonly unsubscribe$: Subject<void> = new Subject<void>();
  private readonly selectedDocumentIds$: BehaviorSubject<Set<string>> = new BehaviorSubject<Set<string>>(null);
  private propagateChange: OnChangeFunction;

  constructor() {
    const searchInputChanges$: Observable<string> = this.searchInput.valueChanges.pipe(
      filter(value => typeof value === 'string'),
      startWith(''),
      takeUntil(this.unsubscribe$)
    );

    this.filteredDocuments$ = combineLatest([searchInputChanges$, this.selectedDocumentIds$]).pipe(
      map(([filterValue, selectedDocumentIds]) =>
        this.documents.filter((document: DocumentInfoModel) => {
          const isNotSelected: boolean = !selectedDocumentIds.has(document.id);
          const hasMatchInName: boolean = stringFilterPredicate(filterValue, document.name);
          return isNotSelected && hasMatchInName;
        })
      )
    );

    this.selectedDocuments$ = this.selectedDocumentIds$.pipe(
      notNil(),
      map((selectedDocumentIds: Set<string>) => this.documents.filter(document => selectedDocumentIds.has(document.id)))
    );

    this.selectedDocuments$.subscribe((selectedDocuments: DocumentInfoModelCollection) => {
      if (!isNullOrUndefined(this.propagateChange)) {
        this.propagateChange(selectedDocuments);
      }
    });
  }

  public autocompleteOptionSelected(event: MatAutocompleteSelectedEvent): void {
    this.selectedDocumentIds$.pipe(first()).subscribe((selectedDocumentIds: Set<string>) => {
      this.searchInput.setValue('');
      const value: DocumentInfoModel = event.option.value as DocumentInfoModel;
      selectedDocumentIds.add(value.id);
      this.selectedDocumentIds$.next(selectedDocumentIds);
    });
  }

  public remove(documentId: string): void {
    this.selectedDocumentIds$.pipe(first()).subscribe(selectedDocumentIds => {
      selectedDocumentIds.delete(documentId);
      this.selectedDocumentIds$.next(selectedDocumentIds);
    });
  }

  public registerOnChange(fn: OnChangeFunction): void {
    this.propagateChange = fn;
  }

  public registerOnTouched(_: Function): void {
    return;
  }

  public writeValue(selectedDocuments: DocumentInfoModelCollection): void {
    this.selectedDocumentIds$.next(new Set(selectedDocuments.map(document => document.id)));
  }
}
