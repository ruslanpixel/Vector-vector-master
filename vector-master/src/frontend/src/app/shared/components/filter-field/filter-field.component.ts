import { Component, EventEmitter, Input, Output } from '@angular/core';
import { ControlValueAccessor, FormControl, NG_VALUE_ACCESSOR } from '@angular/forms';
import { isNullOrUndefined } from '@app/functions';
import { debounceTime, map } from 'rxjs/operators';

@Component({
  selector: 'app-filter-field',
  templateUrl: './filter-field.component.html',
  styleUrls: ['./filter-field.component.scss'],
  providers: [
    {
      provide: NG_VALUE_ACCESSOR,
      multi: true,
      useExisting: FilterFieldComponent
    }
  ]
})
export class FilterFieldComponent implements ControlValueAccessor {
  @Input()
  public set disabled(value: boolean) {
    if (value) {
      this.formControl.disable();
      return;
    }

    this.formControl.enable();
  }

  public get disabled(): boolean {
    return this.formControl.disabled;
  }

  @Input()
  public set value(value: string) {
    this.formControl.setValue(value);
  }
  public readonly formControl: FormControl = new FormControl();

  @Output()
  public readonly filterChanged: EventEmitter<string> = new EventEmitter();

  private onChange: Function | null = null;

  constructor() {
    this.formControl.valueChanges
      .pipe(
        debounceTime(300),
        map(filterValue => (isNullOrUndefined(filterValue) ? '' : filterValue))
      )
      .subscribe(value => {
        this.filterChanged.emit(value);
        if (this.onChange !== null) {
          this.onChange(value);
        }
      });
  }

  public registerOnChange(fn: Function): void {
    this.onChange = fn;
  }

  public registerOnTouched(_: Function): void {
    // Not implemented
  }

  public writeValue(value: string): void {
    this.formControl.setValue(value);
  }

  public resetFilter(): void {
    this.formControl.reset();
  }
}
