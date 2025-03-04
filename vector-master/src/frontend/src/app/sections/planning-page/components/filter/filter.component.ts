import {
  ChangeDetectionStrategy,
  Component,
  EventEmitter,
  Input,
  Output,
  TrackByFunction,
  ViewEncapsulation
} from '@angular/core';
import { ValuePair } from '@app/declarations';
import { isNullOrUndefined, stringFilterPredicate } from '@app/functions';

@Component({
  selector: 'app-filter',
  templateUrl: './filter.component.html',
  styleUrls: ['./filter.component.scss'],
  encapsulation: ViewEncapsulation.Emulated,
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class FilterComponent {
  @Output() public readonly change: EventEmitter<string[]> = new EventEmitter();

  @Input() public filterName: string = '';
  @Input() public valuePairs: ValuePair[] = [];
  @Input() public selectedIds: string[] = [];

  private searchValue: string = '';

  public get filteredValuePairs(): ValuePair[] {
    if (isNullOrUndefined(this.valuePairs)) {
      return null;
    }
    return this.valuePairs.filter((valuePair: ValuePair) => stringFilterPredicate(this.searchValue, valuePair.value));
  }

  public trackByFunction: TrackByFunction<ValuePair> = (_: number, item: ValuePair) => item.id;

  public search(searchValue: string): void {
    this.searchValue = isNullOrUndefined(searchValue) ? '' : searchValue;
  }

  public toggleItem(id: string): void {
    if (isNullOrUndefined(this.selectedIds)) {
      this.selectedIds = [];
    }

    if (!this.selectedIds.includes(id)) {
      this.selectedIds = [...this.selectedIds, id];
      this.change.emit(this.selectedIds.length === 0 ? null : this.selectedIds);
      return;
    }
    this.selectedIds = this.selectedIds.filter((selectedId: string) => selectedId !== id);
    this.change.emit(this.selectedIds.length === 0 ? null : this.selectedIds);
  }
}
