import { Component, EventEmitter, Input, OnDestroy, OnInit, Output, ViewChild } from '@angular/core';
import { FormControl } from '@angular/forms';
import { MatSelect } from '@angular/material/select';
import { isNotNull, isNull } from '@app/functions';
import { fromEvent, Observable, Subscription } from 'rxjs';

interface T {
  [key: string]: unknown;
}

@Component({
  selector: 'app-entity-selector',
  templateUrl: './entity-selector.component.html',
  styleUrls: ['./entity-selector.component.scss']
})
export class EntitySelectorComponent implements OnInit, OnDestroy {
  @Input() public get value(): T {
    return this._valueData;
  }

  public set value(newValue: T) {
    if (Object.is(newValue, this._valueData) || JSON.stringify(newValue) === JSON.stringify(this._valueData)) {
      return;
    }
    this._valueData = isNull(newValue) ? null : newValue;
    this.valueChange.emit(this._valueData);
  }
  @Input() public useFilter: boolean = true;
  @Input() public showNullValue: boolean = false;
  @Input() public placeholder: string;
  @Input() public filterPlaceholder: string = 'Фильтр по имени';
  @Input() public nullValueLabel: string = 'Не выбрано';
  @Input() public entities: T[];
  @Input() public trackByProperty: string;
  @Input() public visibleProperty: string;

  @ViewChild('select')
  private readonly matSelect: MatSelect;
  @Output() public valueChange: EventEmitter<T> = new EventEmitter<T>();
  public filterControl: FormControl = new FormControl(['']);

  private _valueData: T;
  private windowScrollSubscription: Subscription;

  public ngOnInit(): void {
    const windowScrollObservable: Observable<Event> = fromEvent(window, 'scroll');
    this.windowScrollSubscription = windowScrollObservable.subscribe(() => {
      this.matSelect.close();
    });
  }

  public ngOnDestroy(): void {
    this.windowScrollSubscription.unsubscribe();
  }

  public getEntityTrackedProperty(entity: T): string {
    return isNotNull(entity) && isNotNull(entity[this.trackByProperty])
      ? (entity[this.trackByProperty] as string).toString()
      : undefined;
  }

  public getEntityVisibleProperty(entity: T): string {
    return isNotNull(entity) && isNotNull(entity[this.visibleProperty])
      ? (entity[this.visibleProperty] as string).toString()
      : undefined;
  }

  public updateValue(trackedProperty: string): void {
    if (trackedProperty === null) {
      this.value = null;
      return;
    }

    this.value = this.entities.find(
      innerEntity => (innerEntity[this.trackByProperty] as string).toString() === trackedProperty
    );
  }
}
