import { AsyncPipe } from '@angular/common';
import { ChangeDetectionStrategy, Component, ViewEncapsulation } from '@angular/core';
import {
  PlanningServiceTaskModel,
  PlanningTimeFundDateWithServiceTasks,
  PlanningTimeFundRowData,
  PlanningTimeFundUserWithServiceTasks
} from '@app/declarations';
import { PlanningTimeFundLegendCellBase } from '@app/declarations/classes/abstract';
import { ModalsService } from '@app/features/modal/services/modals.service';
import { filterNotNil } from '@app/functions';
import { ServiceTaskSelectorModalComponent } from '@app/modals';
import { PlanningTimeFundRowsService } from '@app/sections/planning-page/services/planning-time-fund-rows.service';
import { PlanningServiceTasksActions } from '@app/stores';
import { Store } from '@ngxs/store';
import { Observable } from 'rxjs';
import { map, switchMap, take, withLatestFrom } from 'rxjs/operators';

@Component({
  selector: 'app-time-fund-user-legend-cell',
  templateUrl: './time-fund-user-legend-cell.component.html',
  styleUrls: ['./time-fund-user-legend-cell.component.scss'],
  encapsulation: ViewEncapsulation.Emulated,
  changeDetection: ChangeDetectionStrategy.OnPush,
  providers: [AsyncPipe]
})
export class TimeFundUserLegendCellComponent extends PlanningTimeFundLegendCellBase<
  PlanningTimeFundUserWithServiceTasks
> {
  public readonly durationWorkingMinutes$: Observable<number> = this.planningTimeFundRowsService
    .durationWorkingMinutes$;

  constructor(
    private readonly store: Store,
    private readonly modalsService: ModalsService,
    protected readonly planningTimeFundRowsService: PlanningTimeFundRowsService
  ) {
    super(planningTimeFundRowsService);
  }

  public expansionToggle(): void {
    this.planningTimeFundRowsService.toggleRowExpansion(this.rowId);
  }

  public getPlannedTime(dates: PlanningTimeFundDateWithServiceTasks[]): Observable<number> {
    return this.durationWorkingMinutes$.pipe(
      map((durationWorkingMinutes: number) => {
        const availableMinutes: number = dates.reduce(
          (minutes: number, date: PlanningTimeFundDateWithServiceTasks) => minutes + date.availableWorkingMinutes,
          0
        );
        return durationWorkingMinutes - availableMinutes;
      })
    );
  }

  public addServiceTask(): void {
    const modalResult$: Observable<string> = this.row$.pipe(
      take(1),
      switchMap((row: PlanningTimeFundRowData) => {
        const selectedServiceTaskIds: string[] = row.data.serviceTasks.map(
          (serviceTask: PlanningServiceTaskModel) => serviceTask.serviceTaskId
        );

        return this.modalsService.open<ServiceTaskSelectorModalComponent, string[], string>(
          ServiceTaskSelectorModalComponent,
          {
            closeOnBackdropClick: true,
            hasBackdrop: true,
            data: selectedServiceTaskIds
          }
        );
      })
    );

    modalResult$
      .pipe(filterNotNil(), withLatestFrom(this.data$))
      .subscribe(([serviceTaskId, data]: [string, PlanningTimeFundUserWithServiceTasks]) => {
        this.store.dispatch(new PlanningServiceTasksActions.AddServiceTask(data.userId, serviceTaskId));
      });
  }
}
