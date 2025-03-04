import { AfterViewInit, ChangeDetectionStrategy, Component, Input, OnDestroy, ViewEncapsulation } from '@angular/core';
import { FormControl } from '@angular/forms';
import { PlanningFilterModel } from '@app/declarations';
import { distinctUntilSerializedChanged, filterNotNil } from '@app/functions';
import { PlanningFilterActions, PlanningFilterState } from '@app/stores';
import { Store } from '@ngxs/store';
import { Observable, Subscription } from 'rxjs';
import { distinctUntilChanged, map } from 'rxjs/operators';

@Component({
  selector: 'app-accepting-filter',
  templateUrl: './accepting-filter.component.html',
  styleUrls: ['./accepting-filter.component.scss'],
  encapsulation: ViewEncapsulation.Emulated,
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class AcceptingFilterComponent implements AfterViewInit, OnDestroy {
  @Input() public filterName: string = '';
  public readonly formControl: FormControl = new FormControl();
  private readonly filter$: Observable<PlanningFilterModel> = this.store
    .select(PlanningFilterState)
    .pipe(filterNotNil(), distinctUntilSerializedChanged());

  private readonly subscription: Subscription = new Subscription();

  constructor(private readonly store: Store) {}

  public ngAfterViewInit(): void {
    this.setAcceptingFilter();
    this.handleAcceptingFilterSelection();
  }
  public ngOnDestroy(): void {
    this.subscription.unsubscribe();
  }

  private setAcceptingFilter(): void {
    this.filter$
      .pipe(
        map((planningFilters: PlanningFilterModel) => planningFilters.onlyWithDatesInNewStatusCount),
        distinctUntilChanged()
      )
      .subscribe((onlyWithDatesInNewStatusCount: boolean) => {
        this.formControl.setValue(onlyWithDatesInNewStatusCount);
      });
  }

  private handleAcceptingFilterSelection(): void {
    this.subscription.add(
      this.formControl.valueChanges.subscribe((onlyWithDatesInNewStatusCount: boolean) =>
        this.store.dispatch(
          new PlanningFilterActions.Update(onlyWithDatesInNewStatusCount, 'onlyWithDatesInNewStatusCount')
        )
      )
    );
  }
}
