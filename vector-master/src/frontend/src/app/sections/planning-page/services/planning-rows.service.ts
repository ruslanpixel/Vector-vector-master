import { Injectable, OnDestroy } from '@angular/core';
import {
  PlanningFilterModel,
  PlanningLegendModel,
  PlanningPageMode,
  PlanningRowData,
  PlanningRowType
} from '@app/declarations';
import { PlanningProjectToRowConverter } from '@app/declarations/classes/planning-converters';
import {
  distinctUntilSerializedChanged,
  filterFalsy,
  filterNotNil,
  filterTruthy,
  isNullOrUndefined
} from '@app/functions';
import { PlanningFilterState, PlanningLegendState } from '@app/stores';
import { Store } from '@ngxs/store';
import { BehaviorSubject, combineLatest, Observable, Subscription } from 'rxjs';
import { map, shareReplay, switchMap, take } from 'rxjs/operators';

@Injectable()
export class PlanningRowsService implements OnDestroy {
  public readonly isLoading$: BehaviorSubject<boolean> = new BehaviorSubject(true);

  public readonly mode$: BehaviorSubject<PlanningPageMode> = new BehaviorSubject(PlanningPageMode.Plan);

  private readonly legend$: Observable<PlanningLegendModel> = this.store
    .select(PlanningLegendState)
    .pipe(filterNotNil(), shareReplay(1));

  private readonly planningFilter$: Observable<PlanningFilterModel> = this.store
    .select(PlanningFilterState)
    .pipe(filterNotNil(), distinctUntilSerializedChanged());

  private readonly needToExpandAllRows$: Observable<boolean> = this.planningFilter$.pipe(
    filterNotNil(),
    map(
      (planningFilter: PlanningFilterModel) =>
        planningFilter.onlyWithDatesInNewStatusCount ||
        !isNullOrUndefined(planningFilter.taskStatuses) ||
        !isNullOrUndefined(planningFilter.userIds)
    )
  );

  private readonly expandedRowIds$: BehaviorSubject<Set<string>> = new BehaviorSubject(new Set());

  private readonly rowsTree$: Observable<PlanningRowData[]> = combineLatest([
    this.legend$,
    this.expandedRowIds$,
    this.needToExpandAllRows$
  ]).pipe(
    map(([legend, expandedRowIds, needToExpandAllRows]: [PlanningLegendModel, Set<string>, boolean]) => {
      const planningProjectToRowConverter: PlanningProjectToRowConverter = new PlanningProjectToRowConverter(
        null,
        expandedRowIds,
        needToExpandAllRows
      );

      return planningProjectToRowConverter.convertEntitiesToRows(legend.projects);
    }),
    shareReplay(1)
  );

  public readonly planningRows$: Observable<PlanningRowData[]> = this.rowsTree$.pipe(
    map((rows: PlanningRowData[]) => PlanningRowsService.rowsToPlaneRows(rows)),
    shareReplay(1)
  );

  public readonly planningRowsMap$: Observable<Map<string, PlanningRowData>> = this.planningRows$.pipe(
    map((highlightedPlanningRows: PlanningRowData[]) =>
      highlightedPlanningRows.reduce(
        (planningRowsMap: Map<string, PlanningRowData>, highlightedPlanningRow: PlanningRowData) => {
          if (highlightedPlanningRow.show) {
            planningRowsMap.set(highlightedPlanningRow.id, highlightedPlanningRow);
          }
          return planningRowsMap;
        },
        new Map()
      )
    ),
    shareReplay(1)
  );

  private readonly subscription: Subscription = new Subscription();

  constructor(private readonly store: Store) {
    this.setInitialRowsExpansion();

    this.subscription.add(this.handleAllRowsExpansion());
  }

  public ngOnDestroy(): void {
    this.subscription.unsubscribe();
  }

  public toggleRowExpansion(rowId: string): void {
    this.expandedRowIds$.pipe(take(1)).subscribe((expandedRowIds: Set<string>) => {
      if (!expandedRowIds.has(rowId)) {
        expandedRowIds.add(rowId);
        this.expandedRowIds$.next(expandedRowIds);
        return;
      }
      expandedRowIds.delete(rowId);
      this.expandedRowIds$.next(expandedRowIds);
    });
  }

  private setInitialRowsExpansion(): void {
    this.needToExpandAllRows$
      .pipe(
        filterNotNil(),
        take(1),
        filterFalsy(),
        switchMap(() => this.planningRows$),
        take(1)
      )
      .subscribe((planningRows: PlanningRowData[]) => {
        const expandedRowIds: string[] = planningRows.reduce((ids: string[], planningRow: PlanningRowData) => {
          if (planningRow.type === PlanningRowType.Stage || planningRow.type === PlanningRowType.UserTask) {
            ids.push(planningRow.id);
          }
          return ids;
        }, []);
        this.expandedRowIds$.next(new Set(expandedRowIds));
      });
  }

  private handleAllRowsExpansion(): Subscription {
    return this.needToExpandAllRows$.pipe(filterTruthy()).subscribe(() => this.expandAllRows());
  }

  private expandAllRows(): void {
    this.planningRows$
      .pipe(
        take(1),
        map((planningRows: PlanningRowData[]) => planningRows.map((planningRow: PlanningRowData) => planningRow.id))
      )
      .subscribe((allPlanningRowIds: string[]) => this.expandedRowIds$.next(new Set(allPlanningRowIds)));
  }

  private static rowsToPlaneRows(rows: PlanningRowData[]): PlanningRowData[] {
    const planeRows: PlanningRowData[] = [];
    for (const row of rows) {
      planeRows.push(row);
      planeRows.push(...PlanningRowsService.rowsToPlaneRows(row.children));
    }
    return planeRows;
  }
}
