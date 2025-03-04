import { ChangeDetectionStrategy, Component, EventEmitter, Input, OnDestroy, Output } from '@angular/core';
import { ValuePair } from '@app/declarations';
import { stringFilterPredicate } from '@app/functions/string-filter-predicate.function';
import { ClickOutsideDirective } from '@app/shared/directives/click-outside.directive';
import { BehaviorSubject, Observable, Subject } from 'rxjs';
import { map, takeUntil } from 'rxjs/operators';

@Component({
  selector: 'app-filter-selector',
  templateUrl: './filter-selector.component.html',
  styleUrls: ['./filter-selector.component.scss'],
  providers: [ClickOutsideDirective],
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class FilterSelectorComponent implements OnDestroy {
  private readonly unsubscribe$: Subject<void> = new Subject();
  private internalSelectedIds: Set<string> = new Set<string>();

  public readonly filter$: BehaviorSubject<string> = new BehaviorSubject('');
  public readonly empty$: Observable<boolean>;

  @Input() public valuePairs: ValuePair[] = [];

  @Input()
  public set selectedIds(value: Set<string>) {
    this.internalSelectedIds = new Set<string>(value);
  }

  public get selectedIds(): Set<string> {
    return this.internalSelectedIds;
  }

  @Output() public canceled: EventEmitter<void> = new EventEmitter<void>();
  @Output() public applied: EventEmitter<Set<string>> = new EventEmitter<Set<string>>();
  @Output() public resetFilter: EventEmitter<Set<string>> = new EventEmitter<Set<string>>();

  public filteredValuePairs$: Observable<ValuePair[]>;

  constructor() {
    this.filteredValuePairs$ = this.filter$.pipe(
      takeUntil(this.unsubscribe$),
      map(filter => this.valuePairs.filter(pair => stringFilterPredicate(filter, pair.value)))
    );

    this.empty$ = this.filteredValuePairs$.pipe(
      takeUntil(this.unsubscribe$),
      map(pairs => pairs.length === 0)
    );
  }

  public ngOnDestroy(): void {
    this.unsubscribe$.next();
    this.unsubscribe$.complete();
  }

  public isSelected(id: string): boolean {
    return this.selectedIds.has(id);
  }

  public toggleSelection(id: string): void {
    if (this.selectedIds.has(id)) {
      this.selectedIds.delete(id);
    } else {
      this.selectedIds.add(id);
    }
  }

  public applyFilter(filter: string): void {
    this.filter$.next(filter);
  }

  public save(): void {
    this.applied.emit(this.selectedIds);
  }

  public cancel(): void {
    this.canceled.emit();
  }
  public reset(): void {
    this.resetFilter.emit();
  }

  public trackByFn(index: number): string {
    return index.toString();
  }
}
