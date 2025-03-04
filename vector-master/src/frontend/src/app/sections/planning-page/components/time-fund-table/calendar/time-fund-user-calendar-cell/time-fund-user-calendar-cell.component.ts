import { ChangeDetectionStrategy, Component, ViewEncapsulation } from '@angular/core';
import {
  PlanningServiceTaskModel,
  PlanningTimeFundDateModel,
  PlanningTimeFundRowData,
  PlanningTimeFundUserWithServiceTasks,
  ServiceTaskModel
} from '@app/declarations';
import { PlanningTimeFundCalendarCellBase } from '@app/declarations/classes/abstract';
import { minutesToHoursAndMinutes } from '@app/functions';
import { PlanningTimeFundRowsService } from '@app/sections/planning-page/services/planning-time-fund-rows.service';
import { CalendarService } from '@app/services';
import { ServiceTasksState } from '@app/stores';
import { Store } from '@ngxs/store';
import { combineLatest, Observable } from 'rxjs';
import { map } from 'rxjs/operators';

interface CellValue {
  availableWorkingMinutes: number;
  serviceTasksMinutes: number;
}

@Component({
  selector: 'app-time-fund-user-calendar-cell',
  templateUrl: './time-fund-user-calendar-cell.component.html',
  styleUrls: ['./time-fund-user-calendar-cell.component.scss'],
  encapsulation: ViewEncapsulation.Emulated,
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class TimeFundUserCalendarCellComponent extends PlanningTimeFundCalendarCellBase<
  PlanningTimeFundDateModel,
  PlanningTimeFundUserWithServiceTasks
> {
  private readonly serviceTasks$: Observable<ServiceTaskModel[]> = this.store.select(ServiceTasksState);

  constructor(
    private readonly store: Store,
    protected readonly planningTimeFundRowsService: PlanningTimeFundRowsService,
    protected readonly calendarService: CalendarService
  ) {
    super(planningTimeFundRowsService, calendarService);
  }

  public getValue(): Observable<CellValue> {
    return this.row$.pipe(
      map((row: PlanningTimeFundRowData<PlanningTimeFundUserWithServiceTasks>) => {
        const availableWorkingMinutes: number = row.data.dates[this.columnIndex].availableWorkingMinutes;
        const serviceTasksMinutes: number = row.data.serviceTasks.reduce(
          (minutes: number, serviceTask: PlanningServiceTaskModel) =>
            minutes + serviceTask.dates[this.columnIndex].plannedMinutes,
          0
        );
        return {
          availableWorkingMinutes,
          serviceTasksMinutes
        };
      })
    );
  }

  public getServiceTasksText(): Observable<string> {
    return combineLatest([this.serviceTasks$, this.data$]).pipe(
      map(([serviceTasks, data]: [ServiceTaskModel[], PlanningTimeFundUserWithServiceTasks]) => {
        return data.serviceTasks
          .reduce((result: string[], rowServiceTask: PlanningServiceTaskModel) => {
            const serviceTaskShortName: string = serviceTasks.find(
              (serviceTask: ServiceTaskModel) => serviceTask.id === rowServiceTask.serviceTaskId
            )?.shortName;
            const plannedMinutes: number = rowServiceTask.dates[this.columnIndex].plannedMinutes;

            if (plannedMinutes > 0) {
              result.push(
                `${serviceTaskShortName} - ${minutesToHoursAndMinutes(
                  rowServiceTask.dates[this.columnIndex].plannedMinutes
                )}`
              );
            }

            return result;
          }, [])
          .join(', ');
      })
    );
  }
}
