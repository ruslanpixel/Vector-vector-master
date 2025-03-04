import { ChangeDetectionStrategy, Component, OnDestroy } from '@angular/core';
import { FormControl } from '@angular/forms';
import { Params } from '@angular/router';
import { Duration } from '@app/declarations';
import { isNonEmptyObject, isNullOrUndefined } from '@app/functions';
import { durationValidator } from '@app/functions/validators/duration.valudator';
import { AnalyticsTimePeriodService } from '@app/services/analytics-time-period.service';
import { BehaviorSubject, combineLatest, Observable, Subscription } from 'rxjs';
import { distinctUntilChanged, filter, take } from 'rxjs/operators';

import { AnalyticsBreadcrumbService } from '../services/analytics-breadcrumb.service';
import { AnalyticsFilterDataService } from '../services/analytics-filter-data.service';
import { AnalyticsProjectsDataService } from '../services/analytics-projects-data.service';
import { AnalyticsRouteService } from '../services/analytics-route.service';
import { AnalyticsTeamsDataService } from '../services/analytics-teams-data.service';

/** @deprecated */

@Component({
  selector: 'app-analytics-page',
  templateUrl: './analytics-page.component.html',
  styleUrls: ['./analytics-page.component.scss'],
  changeDetection: ChangeDetectionStrategy.OnPush,
  providers: [
    AnalyticsFilterDataService,
    AnalyticsTimePeriodService,
    AnalyticsRouteService,
    AnalyticsBreadcrumbService,
    AnalyticsProjectsDataService,
    AnalyticsTeamsDataService
  ]
})
export class AnalyticsPageComponent implements OnDestroy {
  public readonly durationSelector: FormControl = new FormControl();
  public readonly isOnlyByPeriod: FormControl = new FormControl(false);
  public readonly filterField: FormControl = new FormControl();
  public readonly routeParams$: Observable<Params> = this.analyticsRouteService.routeParams$;
  public readonly isOnTeamsPath$: Observable<boolean> = this.analyticsRouteService.isOnTeamsPath$;
  public readonly isShowSlider$: BehaviorSubject<boolean> = new BehaviorSubject<boolean>(true);
  private readonly subscription: Subscription = new Subscription();
  constructor(
    private readonly analyticsFilterDataService: AnalyticsFilterDataService,
    private readonly analyticsProjectsDataService: AnalyticsProjectsDataService,
    private readonly analyticsTimePeriodService: AnalyticsTimePeriodService,
    private readonly analyticsRouteService: AnalyticsRouteService
  ) {
    this.analyticsTimePeriodService.timePeriod$.pipe(take(1)).subscribe((duration: Duration) => {
      this.durationSelector.setValue(duration);
    });
    this.durationSelector.setValidators(durationValidator());

    this.subscription.add(this.onChangeDuration()).add(this.resetFilterField()).add(this.sliderVisibility());
  }

  public setSearchValue(searchValue: string): void {
    this.analyticsFilterDataService.searchValue$.next(searchValue);
  }
  public onSliderToggle(): void {
    this.analyticsProjectsDataService.isOnlyByPeriod$.next(this.isOnlyByPeriod.value);
  }

  public ngOnDestroy(): void {
    this.subscription.unsubscribe();
  }

  private onChangeDuration(): Subscription {
    return this.durationSelector.valueChanges
      .pipe(filter(() => isNullOrUndefined(this.durationSelector.errors)))
      .subscribe((duration: Duration) => {
        this.analyticsTimePeriodService.setTimePeriod(duration);
      });
  }

  private resetFilterField(): Subscription {
    return this.routeParams$.pipe(distinctUntilChanged()).subscribe(() => this.filterField.reset());
  }

  private sliderVisibility(): Subscription {
    return combineLatest([
      this.routeParams$.pipe(distinctUntilChanged()),
      this.isOnTeamsPath$
    ]).subscribe(([params, isOnTeamsPath]: [Params, boolean]) =>
      this.isShowSlider$.next(!isNonEmptyObject(params) && !isOnTeamsPath)
    );
  }
}
