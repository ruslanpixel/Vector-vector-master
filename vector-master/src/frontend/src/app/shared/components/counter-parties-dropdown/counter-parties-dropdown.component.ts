import { ChangeDetectionStrategy, Component, Inject, Input } from '@angular/core';
import { CounterPartModel } from '@app/declarations';
import { CounterPartType } from '@app/declarations/enums/counterpart-type.enum';
import { stringFilterPredicate } from '@app/functions/string-filter-predicate.function';
import { injectionToken, SelectorService } from '@app/services/selector.service';
import { CounterpartiesState } from '@app/stores';
import { Store } from '@ngxs/store';
import { BehaviorSubject, combineLatest, Observable } from 'rxjs';
import { map } from 'rxjs/operators';

@Component({
  selector: 'app-counter-parties-dropdown',
  templateUrl: './counter-parties-dropdown.component.html',
  styleUrls: ['./counter-parties-dropdown.component.scss'],
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class CounterPartiesDropdownComponent {
  public readonly filter$: BehaviorSubject<string> = new BehaviorSubject<string>('');
  public readonly counterParties$: Observable<CounterPartModel[]>;
  public readonly CounterPartType: typeof CounterPartType = CounterPartType;

  @Input()
  public multiple: boolean;

  constructor(
    @Inject(injectionToken)
    public readonly sandbox: SelectorService<CounterPartModel>,
    private readonly store: Store
  ) {
    const filterMapper: (data: CounterPartModel[], filterValue: string) => CounterPartModel[] = (
      data: CounterPartModel[],
      filterValue: string
    ): CounterPartModel[] =>
      data.filter(
        item =>
          stringFilterPredicate(filterValue, item.fullName) ||
          stringFilterPredicate(filterValue, item.description) ||
          stringFilterPredicate(filterValue, item.taxpayerNumber) ||
          stringFilterPredicate(filterValue, item.industrialEnterprisesClassifier)
      );

    this.counterParties$ = combineLatest([this.store.select(CounterpartiesState), this.filter$]).pipe(
      map(([data, filter]: [CounterPartModel[], string]) => filterMapper(data, filter))
    );
  }

  public isSelected(id: string): Observable<boolean> {
    return this.sandbox.selectedElementIds$.pipe(map(selectedItems => selectedItems.includes(id)));
  }

  public setFilter(value: string): void {
    this.filter$.next(value);
  }

  public select(element: CounterPartModel): void {
    if (this.multiple) {
      this.sandbox.toggleElement(element);
    } else {
      this.sandbox.setup([element]);
    }
  }

  public trackByFn(_: number, model: CounterPartModel): string {
    return model.id;
  }
}
