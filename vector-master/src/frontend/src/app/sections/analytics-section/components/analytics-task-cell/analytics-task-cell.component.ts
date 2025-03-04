import { Component, OnInit } from '@angular/core';
import { PermissionName, PermissionType, TaskDetailDrawerData } from '@app/declarations';
import { TaskStatus } from '@app/declarations/enums/task-status.enum';
import { TaskDetailComponent } from '@app/drawers/task-detail';
import { DrawersService } from '@app/features/drawer/services/drawers.service';
import { filterTruthy, getPermissionString } from '@app/functions';
import { TasksRowModel } from '@app/sections/analytics-section/models/tasks-row.model';
import { FormatTranslationKeyPipe } from '@app/shared/pipes';
import { CurrentUserState } from '@app/stores';
import { TranslatePipe } from '@ngx-translate/core';
import { Store } from '@ngxs/store';
import { Observable } from 'rxjs';
import { take } from 'rxjs/operators';

import { BaseCellComponent } from '../base-cell.component';

@Component({
  selector: 'app-analytics-task-cell',
  templateUrl: './analytics-task-cell.component.html',
  styleUrls: ['./analytics-task-cell.component.scss'],
  providers: [TranslatePipe, FormatTranslationKeyPipe]
})
export class AnalyticsTaskCellComponent extends BaseCellComponent<string, TasksRowModel> implements OnInit {
  public aggregateStatus: TaskStatus;

  public readonly hasTasksReadPermission$: Observable<boolean> = this.store.select(
    CurrentUserState.hasTargetPermission(getPermissionString(PermissionName.Tasks, PermissionType.Read))
  );

  constructor(private readonly drawersService: DrawersService, private readonly store: Store) {
    super();
  }

  public ngOnInit(): void {
    this.aggregateStatus = this.rowData.aggregateStatus;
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
