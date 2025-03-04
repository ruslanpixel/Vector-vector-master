import { ChangeDetectionStrategy, Component, Input } from '@angular/core';
import {
  CalendarHeaderCell,
  PermissionName,
  PermissionType,
  RowDataCellWorkPlanReport,
  RowDataWorkPlanReport,
  TaskDetailDrawerData
} from '@app/declarations';
import { TaskDetailComponent } from '@app/drawers/task-detail';
import { DrawersService } from '@app/features/drawer/services/drawers.service';
import { filterTruthy, getPermissionString } from '@app/functions';
import { isNullOrUndefined } from '@app/functions/is-null-or-undefined.function';
import { TimeSheetHeaderService } from '@app/services/time-sheet-header.service';
import { CurrentUserState } from '@app/stores';
import { Store } from '@ngxs/store';
import { Observable } from 'rxjs';
import { map, take } from 'rxjs/operators';

@Component({
  selector: 'app-data-view-table',
  templateUrl: './data-view-table.component.html',
  styleUrls: ['./data-view-table.component.scss'],
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class DataViewTableComponent {
  @Input()
  public header: CalendarHeaderCell[];

  @Input()
  public dynamicData: RowDataWorkPlanReport[];

  public readonly hasTasksReadPermission$: Observable<boolean> = this.store.select(
    CurrentUserState.hasTargetPermission(getPermissionString(PermissionName.Tasks, PermissionType.Read))
  );

  constructor(
    private readonly timesheetHeaderService: TimeSheetHeaderService,
    private readonly drawersService: DrawersService,
    private readonly store: Store
  ) {}

  public getColorClassName(
    cell: RowDataCellWorkPlanReport,
    row: RowDataWorkPlanReport,
    dayIndex: number
  ): Observable<string> {
    return this.timesheetHeaderService.getCellByIndex(dayIndex).pipe(
      map((calendarHeaderCell: CalendarHeaderCell) => {
        if (!isNullOrUndefined(calendarHeaderCell)) {
          const tastDateRangeStart: Date = row.taskDateRange.start;
          const taskDateRangeEnd: Date = row.taskDateRange.end;
          const cellDate: Date = calendarHeaderCell.date;

          if (!(cellDate >= tastDateRangeStart && cellDate <= taskDateRangeEnd)) {
            if (cell.isDayOff) {
              return 'not-in-task-range_day-off';
            }

            return 'not-in-task-range';
          }
        }

        if (cell.serviceTaskShortName !== null) {
          return 'service-task-name';
        }

        if (cell.isDayOff) {
          return 'day-off';
        }

        return '';
      })
    );
  }
  public openTaskInfo(taskId: string): void {
    this.hasTasksReadPermission$.pipe(take(1), filterTruthy()).subscribe(() => {
      this.drawersService.open<TaskDetailComponent, TaskDetailDrawerData>(TaskDetailComponent, {
        data: {
          taskId,
          canEdit: true
        },
        float: 'right',
        closeOnBackdropClick: true,
        hasBackdrop: true
      });
    });
  }
}
