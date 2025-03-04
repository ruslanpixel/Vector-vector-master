import { CdkVirtualScrollViewport } from '@angular/cdk/scrolling';
import { ChangeDetectionStrategy, Component, OnDestroy, ViewChild, ViewEncapsulation } from '@angular/core';
import { TASK_STATUSES } from '@app/constants';
import { TaskCardModel, TaskStatus, TaskStatusInfo } from '@app/declarations';
import { filterNotNil, isNonEmptyArray, sortByProperty } from '@app/functions';
import { TaskCardsActions, TaskCardsState } from '@app/stores';
import { Store } from '@ngxs/store';
import { Observable } from 'rxjs';
import { map } from 'rxjs/operators';

import { TimesheetCardFlippingService } from './services/timesheet-card-flipping.service';
import { TimesheetDragNDropService } from './services/timesheet-drag-n-drop.service';

@Component({
  selector: 'app-timesheet-page',
  templateUrl: './timesheet-page.component.html',
  styleUrls: ['./timesheet-page.component.scss'],
  encapsulation: ViewEncapsulation.Emulated,
  changeDetection: ChangeDetectionStrategy.OnPush,
  providers: [TimesheetDragNDropService]
})
export class TimesheetPageComponent implements OnDestroy {
  @ViewChild(CdkVirtualScrollViewport) public virtualScrollViewport: CdkVirtualScrollViewport;

  public readonly taskStatuses: TaskStatusInfo[] = Array.from(TASK_STATUSES.values());

  private readonly taskCards$: Observable<Map<TaskStatus, TaskCardModel[]>> = this.store.select(
    TaskCardsState.getTaskCards()
  );

  public readonly sortedTaskCards$: Observable<Map<TaskStatus, TaskCardModel[]>> = this.taskCards$.pipe(
    filterNotNil(),
    map((taskCards: Map<TaskStatus, TaskCardModel[]>) => {
      const sortedMap: Map<TaskStatus, TaskCardModel[]> = new Map();
      for (const taskStatus of this.taskStatuses) {
        const sortedTaskCards: TaskCardModel[] = sortByProperty(taskCards.get(taskStatus.status), [
          'duration.end',
          'name'
        ]);
        sortedMap.set(taskStatus.status, sortedTaskCards);
      }
      return sortedMap;
    })
  );

  public readonly taskCardsRows$: Observable<TaskCardModel[][]> = this.sortedTaskCards$.pipe(
    map((taskCards: Map<TaskStatus, TaskCardModel[]>) => {
      const maxTasksCount: number = this.taskStatuses.reduce((maxCount: number, taskStatus: TaskStatusInfo) => {
        const tasksCount: number = taskCards.get(taskStatus.status).length;
        if (tasksCount > maxCount) {
          return tasksCount;
        }
        return maxCount;
      }, 0);

      const rows: TaskCardModel[][] = [];
      for (let i: number = 0; i < maxTasksCount; i++) {
        const row: TaskCardModel[] = [];
        for (const taskStatus of this.taskStatuses) {
          row.push(taskCards.get(taskStatus.status)[i]);
        }
        rows.push(row);
      }
      return rows;
    })
  );

  public isEmptySortedCards$: Observable<boolean> = this.sortedTaskCards$.pipe(
    map((taskCardsMap: Map<TaskStatus, TaskCardModel[]>) => {
      const taskCardArrays: TaskCardModel[][] = Array.from(taskCardsMap.values());
      return taskCardArrays.every((taskCards: TaskCardModel[]) => !isNonEmptyArray(taskCards));
    })
  );

  constructor(
    private readonly store: Store,
    private readonly timesheetCardFlippingService: TimesheetCardFlippingService
  ) {}

  public ngOnDestroy(): void {
    this.store.dispatch(new TaskCardsActions.Clear());
    this.timesheetCardFlippingService.clearData();
  }
}
