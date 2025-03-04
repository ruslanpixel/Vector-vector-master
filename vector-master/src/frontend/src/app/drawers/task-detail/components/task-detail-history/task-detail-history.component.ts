import { Component, OnDestroy } from '@angular/core';
import { FormatTranslationKeyPipe } from '@app/shared/pipes';
import { TranslatePipe } from '@ngx-translate/core';
import { Observable, Subject } from 'rxjs';
import { map, takeUntil } from 'rxjs/operators';

import { TaskHistoryItemType } from '../../../../declarations/enums/task-history-item-type.enum';
import {
  TaskDetailHistoryStorageService,
  TaskHistoryItemRichModel
} from '../../services/task-detail-history-storage.service';

@Component({
  selector: 'app-task-detail-history',
  templateUrl: './task-detail-history.component.html',
  styleUrls: ['./task-detail-history.component.scss'],
  providers: [TranslatePipe, FormatTranslationKeyPipe]
})
export class TaskDetailHistoryComponent implements OnDestroy {
  public history$: Observable<TaskHistoryItemRichModel[]>;
  public isLoading$: Observable<boolean>;
  public isEmpty$: Observable<boolean>;
  public taskHistoryItemType: typeof TaskHistoryItemType = TaskHistoryItemType;

  private readonly unsubscribe$: Subject<void> = new Subject<void>();

  constructor(private readonly taskDetailHistoryService: TaskDetailHistoryStorageService) {
    this.history$ = this.taskDetailHistoryService.history$.pipe(takeUntil(this.unsubscribe$));
    this.isLoading$ = this.taskDetailHistoryService.isLoading$.pipe(takeUntil(this.unsubscribe$));
    this.isEmpty$ = this.history$.pipe(
      map(historyItems => historyItems.length === 0),
      takeUntil(this.unsubscribe$)
    );
  }

  public ngOnDestroy(): void {
    this.unsubscribe$.next();
    this.unsubscribe$.complete();
  }
}
