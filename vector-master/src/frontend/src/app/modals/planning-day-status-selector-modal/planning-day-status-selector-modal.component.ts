import { ChangeDetectionStrategy, Component, Inject, ViewEncapsulation } from '@angular/core';
import { MODAL_DATA_TOKEN } from '@app/constants';
import {
  AcceptStatus,
  ChangeMultipleDayStatusModel,
  PlanningDataModel,
  PlanningDayStatusSelectorModalData
} from '@app/declarations';
import { isNullOrUndefined } from '@app/functions';
import { PlanningDataActions, PlanningDataState } from '@app/stores';
import { Store } from '@ngxs/store';
import { isSameDay } from 'date-fns';
import { BehaviorSubject } from 'rxjs';
import { take } from 'rxjs/operators';

@Component({
  selector: 'app-planning-day-status-selector-modal',
  templateUrl: './planning-day-status-selector-modal.component.html',
  styleUrls: ['./planning-day-status-selector-modal.component.scss'],
  encapsulation: ViewEncapsulation.Emulated,
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class PlanningDayStatusSelectorModalComponent {
  public readonly acceptStatus: typeof AcceptStatus = AcceptStatus;
  public lastSelectedStatus$: BehaviorSubject<AcceptStatus> = new BehaviorSubject(null);

  private planningDataStapshot: PlanningDataModel;

  constructor(
    @Inject(MODAL_DATA_TOKEN) public readonly data: PlanningDayStatusSelectorModalData,
    private readonly store: Store
  ) {
    this.setPlanningDataSnapshot();
  }

  public dateStatusSelectedHandler(status: AcceptStatus): void {
    this.lastSelectedStatus$.pipe(take(1)).subscribe((lastSelectedStatus: AcceptStatus) => {
      if (!isNullOrUndefined(lastSelectedStatus) && lastSelectedStatus === status) {
        this.undo();
        return;
      }
      this.lastSelectedStatus$.next(status);

      const changeMultipleDayStatusData: ChangeMultipleDayStatusModel = {
        taskId: this.data.rowData.taskId,
        userTaskId: this.data.rowData.userTaskId,
        userId: this.data.rowData.userId,
        status,
        days: this.data.selectedDates
      };
      this.store.dispatch(new PlanningDataActions.SetDaysStatus(changeMultipleDayStatusData));
    });
  }

  private setPlanningDataSnapshot(): void {
    this.store.selectOnce(PlanningDataState).subscribe((planningDataStapshot: PlanningDataModel) => {
      this.planningDataStapshot = planningDataStapshot;
    });
  }

  private undo(): void {
    const changeMultipleDayStatusDataMap: Map<
      AcceptStatus,
      ChangeMultipleDayStatusModel
    > = this.getChangeMultipleDayStatusDataMap();

    for (const cell of this.data.timeRow.cells) {
      const isTargetCell: boolean = this.data.selectedDates.some((date: Date) => isSameDay(date, cell.date));
      if (!isTargetCell) {
        continue;
      }
      const changeMultipleDayStatusData: ChangeMultipleDayStatusModel = changeMultipleDayStatusDataMap.get(cell.status);
      changeMultipleDayStatusDataMap.set(cell.status, {
        ...changeMultipleDayStatusData,
        days: [...changeMultipleDayStatusData.days, cell.date]
      });
    }

    const undoData: ChangeMultipleDayStatusModel[] = Array.from(changeMultipleDayStatusDataMap.values()).filter(
      (data: ChangeMultipleDayStatusModel) => data.days.length > 0
    );

    this.store.dispatch(
      new PlanningDataActions.UndoDayStatusChanges(this.data.rowData.taskId, this.planningDataStapshot, undoData)
    );
    this.lastSelectedStatus$.next(null);
  }

  private getChangeMultipleDayStatusDataMap(): Map<AcceptStatus, ChangeMultipleDayStatusModel> {
    const defaultChangeMultipleDayStatusData: ChangeMultipleDayStatusModel = {
      taskId: this.data.rowData.taskId,
      userTaskId: this.data.rowData.userTaskId,
      userId: this.data.rowData.userId,
      status: AcceptStatus.New,
      days: []
    };

    return new Map(
      Object.keys(AcceptStatus).map((status: AcceptStatus) => [
        status,
        {
          ...defaultChangeMultipleDayStatusData,
          status
        }
      ])
    );
  }
}
