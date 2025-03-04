import { Component, Inject, Input, ViewChild } from '@angular/core';
import { ControlValueAccessor, NG_VALUE_ACCESSOR } from '@angular/forms';
import { MatChipList } from '@angular/material/chips';
import { CounterPartModel } from '@app/declarations';
import { isNull, isNullOrUndefined } from '@app/functions';
import { injectionToken, SelectorService } from '@app/services/selector.service';

export function providerFactory(): SelectorService<CounterPartModel> {
  return new SelectorService<CounterPartModel>();
}

@Component({
  selector: 'app-counter-parties-selector',
  templateUrl: './counter-parties-selector.component.html',
  styleUrls: ['./counter-parties-selector.component.scss'],
  providers: [
    {
      provide: NG_VALUE_ACCESSOR,
      useExisting: CounterPartiesSelectorComponent,
      multi: true
    },
    {
      provide: injectionToken,
      useFactory: providerFactory
    }
  ]
})
export class CounterPartiesSelectorComponent implements ControlValueAccessor {
  private onChanges: Function;

  @ViewChild(MatChipList, { static: true })
  private readonly chipSelector: MatChipList;

  @Input()
  public multiple: boolean = true;

  @Input()
  public label: string = '';

  public dropdownOpened: boolean = false;

  constructor(@Inject(injectionToken) public readonly sandbox: SelectorService<CounterPartModel>) {
    this.sandbox.selectedElements$.subscribe(elements => {
      this.notifyChanges(elements);
      if (!this.multiple) {
        this.hideDropdown();
      }
    });
  }

  public readonly comparator = (a: CounterPartModel, b: CounterPartModel): boolean => a.id === b.id;

  public registerOnChange(fn: Function): void {
    this.onChanges = fn;
  }

  public registerOnTouched(fn: () => void): void {
    this.chipSelector.registerOnTouched(fn);
  }

  public setDisabledState(isDisabled: boolean): void {
    this.chipSelector.setDisabledState(isDisabled);
  }

  public writeValue(obj: CounterPartModel | CounterPartModel[] | null): void {
    this.chipSelector.writeValue(obj);
    if (!isNull(obj)) {
      this.sandbox.setup(Array.isArray(obj) ? obj : [obj]);
    }
  }

  public hideDropdown(): void {
    this.dropdownOpened = false;
  }

  public toggleDropdown(): void {
    this.dropdownOpened = !this.dropdownOpened;
  }

  private notifyChanges(elements: CounterPartModel[]): void {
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
}
