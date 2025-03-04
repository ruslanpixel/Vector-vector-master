import { AsyncPipe } from '@angular/common';
import { ChangeDetectionStrategy, Component, ViewEncapsulation } from '@angular/core';
import {
  CalendarHeaderCell,
  ConfirmModalData,
  PlanningServiceTaskModel,
  PlanningTimeFundRowData
} from '@app/declarations';
import { PlanningTimeFundLegendCellBase } from '@app/declarations/classes/abstract';
import { ModalsService } from '@app/features/modal/services/modals.service';
import { filterTruthy, isUserPlannningTimeFundRowData } from '@app/functions';
import { ConfirmModalComponent } from '@app/modals';
import { PlanningTimeFundRowsService } from '@app/sections/planning-page/services/planning-time-fund-rows.service';
import { TimeSheetHeaderService } from '@app/services';
import { PlanningServiceTasksActions } from '@app/stores';
import { Store } from '@ngxs/store';
import { Observable } from 'rxjs';
import { switchMap, take, withLatestFrom } from 'rxjs/operators';

@Component({
  selector: 'app-time-fund-service-task-legend-cell',
  templateUrl: './time-fund-service-task-legend-cell.component.html',
  styleUrls: ['./time-fund-service-task-legend-cell.component.scss'],
  encapsulation: ViewEncapsulation.Emulated,
  changeDetection: ChangeDetectionStrategy.OnPush,
  providers: [AsyncPipe]
})
export class TimeFundServiceTaskLegendCellComponent extends PlanningTimeFundLegendCellBase<PlanningServiceTaskModel> {
  constructor(
    private readonly store: Store,
    private readonly timesheetHeaderService: TimeSheetHeaderService,
    private readonly modalsService: ModalsService,
    protected readonly planningTimeFundRowsService: PlanningTimeFundRowsService
  ) {
    super(planningTimeFundRowsService);
  }

  public removeServiceTask(): void {
    const confirmResult$: Observable<boolean> = this.modalsService
      .open<ConfirmModalComponent, ConfirmModalData, boolean>(ConfirmModalComponent, {
        closeOnBackdropClick: true,
        hasBackdrop: true,
        data: {
          message: `Действительно хотите удалить часы по общей задаче в выбранном периоде?
                    (Время по общей задаче вне периода сохранится)`,
          confirmButtonText: 'Подтвердить',
          confirmButtonColor: 'normal',
          cancelButtonText: 'Отмена'
        }
      })
      .pipe(filterTruthy());

    confirmResult$
      .pipe(
        switchMap(() => this.row$.pipe(take(1))),
        withLatestFrom(this.timesheetHeaderService.calendarHeaderCells)
      )
      .subscribe(
        ([row, calendarHeaderCells]: [PlanningTimeFundRowData<PlanningServiceTaskModel>, CalendarHeaderCell[]]) => {
          if (!isUserPlannningTimeFundRowData(row.parent)) {
            return;
          }
          const userId: string = row.parent.data.userId;
          const dates: Date[] = calendarHeaderCells.map(
            (calendarHeaderCell: CalendarHeaderCell) => calendarHeaderCell.date
          );
          this.store.dispatch(new PlanningServiceTasksActions.RemoveServiceTask(userId, row.data.serviceTaskId, dates));
        }
      );
  }
}
