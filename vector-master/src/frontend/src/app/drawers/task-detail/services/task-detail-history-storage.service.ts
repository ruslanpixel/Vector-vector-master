import { Injectable, OnDestroy } from '@angular/core';
import { Reducer, UserShortModel } from '@app/declarations';
import { filterNotNil, isFakeId, isNullOrUndefined } from '@app/functions';
import { requestWrapper } from '@app/functions/rxjs-operators/request-wrapper';
import { TasksRequestsService } from '@app/services';
import { CurrentUserState, UsersState } from '@app/stores';
import { Store } from '@ngxs/store';
import { BehaviorSubject, iif, merge, Observable, of, Subject } from 'rxjs';
import {
  distinctUntilChanged,
  map,
  scan,
  shareReplay,
  switchMap,
  take,
  takeUntil,
  tap,
  withLatestFrom
} from 'rxjs/operators';

import { TaskHistoryItemType } from '../../../declarations/enums/task-history-item-type.enum';
import { TaskDetailHistoryItemModel } from '../../../declarations/models/task-detail-history-item.model';
import { TaskDetailStatusChangedModel } from '../../../declarations/models/task-detail-status-changed.model';
import { TaskDetailService } from './task-detail.service';

export interface TaskHistoryItemRichModel extends TaskDetailHistoryItemModel {
  createdBy: UserShortModel;
}

@Injectable()
export class TaskDetailHistoryStorageService implements OnDestroy {
  public readonly history$: Observable<TaskHistoryItemRichModel[]>;
  public readonly isLoading$: BehaviorSubject<boolean> = new BehaviorSubject<boolean>(true);

  private readonly unsubscribe$: Subject<void> = new Subject<void>();
  private readonly actions$: Subject<Reducer<TaskDetailHistoryItemModel[]>> = new Subject<
    Reducer<TaskHistoryItemRichModel[]>
  >();

  private readonly users$: Observable<UserShortModel[]> = this.store.select(UsersState);

  constructor(
    private readonly taskDetailService: TaskDetailService,
    private readonly tasksRequestsService: TasksRequestsService,
    private readonly store: Store
  ) {
    const originalData$: Observable<Reducer<TaskDetailHistoryItemModel[]>> = this.taskDetailService.currentTaskId$.pipe(
      filterNotNil(),
      distinctUntilChanged(),
      tap(() => this.isLoading$.next(true)),
      switchMap((taskId: string) =>
        iif(
          () => isFakeId(taskId),
          of([]).pipe<TaskDetailHistoryItemModel[]>(take(1)),
          requestWrapper(this.tasksRequestsService.getHistory(taskId))
        )
      ),
      tap(() => this.isLoading$.next(false)),
      map(
        (
          historyItems: TaskDetailHistoryItemModel[]
        ): Reducer<TaskDetailHistoryItemModel[]> => (): TaskDetailHistoryItemModel[] => historyItems
      ),
      takeUntil(this.unsubscribe$)
    );

    this.history$ = merge(originalData$, this.actions$).pipe(
      scan<Reducer<TaskHistoryItemRichModel[]>, TaskHistoryItemRichModel[]>((storage, reducer) => reducer(storage), []),
      withLatestFrom(this.users$),
      map(([historyItems, users]) =>
        historyItems.map(historyItem => ({
          ...historyItem,
          createdBy: users.find(user => user.id === historyItem.createdById)
        }))
      ),
      shareReplay(1),
      takeUntil(this.unsubscribe$)
    );

    this.taskDetailService.setStatusAction$
      .pipe(withLatestFrom(this.store.select(CurrentUserState.userId())), takeUntil(this.unsubscribe$))
      .subscribe(([changeStatusModel, userId]) => {
        const data: TaskDetailStatusChangedModel = {
          isAutoChange: isNullOrUndefined(changeStatusModel.message),
          message: changeStatusModel.message,
          newStatus: changeStatusModel.status,
          oldStatus: changeStatusModel.oldStatus
        };
        this.add(userId, TaskHistoryItemType.UserTaskStatusChanged, data);
      });
  }

  public ngOnDestroy(): void {
    this.unsubscribe$.next();
    this.unsubscribe$.complete();
  }

  public add<T>(createdById: string, type: TaskHistoryItemType, data: T): void {
    const historyItem: TaskDetailHistoryItemModel = {
      createdById,
      date: new Date(),
      type,
      data
    };
    this.actions$.next(storage => [historyItem, ...storage]);
  }
}
