import { Component, EventEmitter, Input, OnDestroy, OnInit, Output } from '@angular/core';
import { FormControl } from '@angular/forms';
import { Subscription } from 'rxjs';

@Component({
  selector: 'app-search-field',
  templateUrl: './search-field.component.html',
  styleUrls: ['./search-field.component.scss']
})
export class SearchFieldComponent implements OnInit, OnDestroy {
  @Input() public label?: string;
  @Input() public placeholder?: string = '';
  @Input() public get value(): string {
    return this._value;
  }
  public set value(newValue: string) {
    this._value = newValue;
    this.valueChange.emit(this.value);
  }
  @Output() public valueChange: EventEmitter<string> = new EventEmitter<string>();
  public valueControl: FormControl = new FormControl([this.value !== undefined ? this.value : '']);
  private _value: string;
  private readonly _subscription: Subscription = new Subscription();

  public ngOnInit(): void {
    this._subscribeOnValueChanges();
  }

  public ngOnDestroy(): void {
    this._subscription.unsubscribe();
  }

  private _subscribeOnValueChanges(): void {
    this._subscription.add(
      this.valueControl.valueChanges.subscribe((value: string) => {
        this.value = value;
      })
    );
  }
}
