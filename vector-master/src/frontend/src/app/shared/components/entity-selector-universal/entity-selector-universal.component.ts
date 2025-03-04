import { Component, EventEmitter, Input, OnDestroy, OnInit, Output, ViewChild } from '@angular/core';
import { ControlValueAccessor, NG_VALUE_ACCESSOR } from '@angular/forms';
import { MatFormFieldAppearance } from '@angular/material/form-field';
import { MatSelect } from '@angular/material/select';
import { ValuePair } from '@app/declarations';
import { isNullOrUndefined, stringFilterPredicate } from '@app/functions';
import { fromEvent, Observable, Subscription } from 'rxjs';

@Component({
  selector: 'app-entity-selector-universal',
  templateUrl: './entity-selector-universal.component.html',
  styleUrls: ['./entity-selector-universal.component.scss'],
  providers: [
    {
      provide: NG_VALUE_ACCESSOR,
      multi: true,
      useExisting: EntitySelectorUniversalComponent
    }
  ]
})
export class EntitySelectorUniversalComponent implements OnInit, OnDestroy, ControlValueAccessor {
  @Input()
  public set value(value: string | string[]) {
    this._value = value;
    if (!isNullOrUndefined(this.onChange)) {
      this.onChange(value);
    }
  }

  public get value(): string | string[] {
    return this._value;
  }

  @Input()
  public set entities(entities: ValuePair[]) {
    this._entities = !isNullOrUndefined(entities) ? EntitySelectorUniversalComponent.sortEntities(entities) : [];
    this.filter();
  }
  public get entities(): ValuePair[] {
    return this._entities;
  }

  public set searchValue(newValue: string) {
    this._searchValue = newValue;
    this.filter();
  }
  public get searchValue(): string {
    return this._searchValue;
  }

  @Input()
  public hasUnassignedValue: boolean = true;

  @Input()
  public appearance: MatFormFieldAppearance;

  @Input()
  public multiple: boolean = false;

  @Input()
  public required: boolean = false;

  @Input()
  public errorMessage: string = '';
  public entitiesFiltered: ValuePair[] = [];

  @Input()
  public placeholder: string = '';

  @Input()
  public searchPlaceholder: string = '';

  @Output()
  public valueChange: EventEmitter<string> = new EventEmitter<string>();

  public onChange: Function;
  public onTouch: Function;

  @ViewChild('select')
  private readonly matSelect: MatSelect;

  private windowScrollSubscription: Subscription;
  private _searchValue: string = '';
  private _entities: ValuePair[] = [];
  private _value: string | string[];

  public ngOnInit(): void {
    this.subscribeOnWindowScroll();
    this.filter();
  }

  public onChangeHandler(value: string): void {
    this.valueChange.emit(value);
  }

  public openedChangeHandler(opened: boolean): void {
    if (!opened) {
      this.searchValue = '';
    }
  }

  public ngOnDestroy(): void {
    this.windowScrollSubscription.unsubscribe();
  }

  public filter(): void {
    if (isNullOrUndefined(this.searchValue)) {
      this.entitiesFiltered = this.entities;
    } else {
      this.entitiesFiltered = this.entities.filter((element: ValuePair) =>
        stringFilterPredicate(this.searchValue, element.value)
      );
    }
  }

  public registerOnChange(fn: Function): void {
    this.onChange = fn;
  }

  public registerOnTouched(fn: Function): void {
    this.onTouch = fn;
  }

  public writeValue(value: string | string[]): void {
    this._value = value;
  }

  public searchInputKeyDownHandler(event: KeyboardEvent): void {
    const spaceKey: number = 32;
    if (event.keyCode === spaceKey) {
      // Do not propagate spaces to MatSelect, as this would select the currently active option
      event.stopPropagation();
    }
  }

  private subscribeOnWindowScroll(): void {
    const windowScrollObservable: Observable<Event> = fromEvent(window, 'scroll');
    this.windowScrollSubscription = windowScrollObservable.subscribe(() => {
      this.matSelect.close();
    });
  }
  private static sortEntities(entities: ValuePair[]): ValuePair[] {
    return entities.sort((a: ValuePair, b: ValuePair) => {
      const aValue: string = a.value.toLowerCase();
      const bValue: string = b.value.toLowerCase();

      if (aValue < bValue) {
        return -1;
      }
      if (aValue > bValue) {
        return 1;
      }
      return 0;
    });
  }
}
