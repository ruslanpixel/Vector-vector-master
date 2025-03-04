import { ChangeDetectionStrategy, Component, Inject, ViewEncapsulation } from '@angular/core';
import { FormControl } from '@angular/forms';
import { MODAL_DATA_TOKEN } from '@app/constants';
import {
  DateKeyValueModel,
  PlannedDeltaTime,
  PlanningCellData,
  PlanningTimeSelectorModalData
} from '@app/declarations';
import { ModalRef } from '@app/declarations/classes/common';
import { UserTasksRequestsService } from '@app/services';
import { PlanningTimeFundActions } from '@app/stores';
import { Store } from '@ngxs/store';
import { isSameDay } from 'date-fns';
import { Observable } from 'rxjs';
import { map } from 'rxjs/operators';

@Component({
  selector: 'app-planning-time-selector-modal',
  templateUrl: './planning-time-selector-modal.component.html',
  styleUrls: ['./planning-time-selector-modal.component.scss'],
  encapsulation: ViewEncapsulation.Emulated,
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class PlanningTimeSelectorModalComponent {
  public readonly timeSelectorControl: FormControl = new FormControl();

  public readonly maxPlannedMinutes$: Observable<
    number
  > = this.userTasksRequestsService
    .getAvailablePlannedTimeForDates(this.data.rowData.userId, this.data.selectedDates)
    .pipe(
      map((availablePlannedMinutes: DateKeyValueModel[]) =>
        availablePlannedMinutes.reduce(
          (min: number, current: DateKeyValueModel) => (min < current.value ? min : current.value),
          availablePlannedMinutes[0].value
        )
      )
    );

  constructor(
    @Inject(MODAL_DATA_TOKEN) public readonly data: PlanningTimeSelectorModalData,
    private readonly modalRef: ModalRef<null>,
    private readonly store: Store,
    private readonly userTasksRequestsService: UserTasksRequestsService
  ) {
    this.setSelectedMinutes();
  }

  public setSelectedMinutes(): void {
    const minutes: number[] = this.data.timeRow.cells.reduce((minutesArray: number[], cell: PlanningCellData) => {
      const isTargetDate: boolean = this.data.selectedDates.some((date: Date) => isSameDay(date, cell.date));
      if (!isTargetDate) {
        return minutesArray;
      }
      minutesArray.push(cell.plannedMinutes);
      return minutesArray;
    }, []);

    const selectedMinutes: number =
      minutes.length > 0
        ? minutes.reduce((min: number, current: number) => (min < current ? min : current), minutes[0])
        : this.data.cellData.plannedMinutes;

    this.timeSelectorControl.setValue(selectedMinutes, { emitEvent: false });
  }

  public timeSelectorSavedHandler(minutes: number): void {
    const deltaMinutes: PlannedDeltaTime[] = this.data.timeRow.cells.reduce(
      (deltaMinutesArray: PlannedDeltaTime[], cell: PlanningCellData) => {
        const isTargetDate: boolean = this.data.selectedDates.some((date: Date) => isSameDay(date, cell.date));
        if (!isTargetDate) {
          return deltaMinutesArray;
        }
        deltaMinutesArray.push({
          date: cell.date,
          minutes: cell.plannedMinutes - minutes
        });
        return deltaMinutesArray;
      },
      []
    );

    this.store.dispatch(
      new PlanningTimeFundActions.SetPlannedMinutes({
        userTaskId: this.data.rowData.userTaskId,
        taskId: this.data.rowData.taskId,
        userId: this.data.rowData.userId,
        days: this.data.selectedDates,
        minutes,
        deltaMinutes
      })
    );

    this.modalRef.close();
  }
}
