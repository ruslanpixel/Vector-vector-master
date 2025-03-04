import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { TaskDatesModel, TaskUpdateModel } from '@app/declarations';
import { ChecklistIterationShortModel } from '@app/declarations/models/checklist-iteration.model';
import { TaskDetailHistoryItemModel } from '@app/declarations/models/task-detail-history-item.model';
import { TaskDetailModel } from '@app/declarations/models/task-detail.model';
import { combineQueryParams } from '@app/functions';
import { isNullOrUndefined } from '@app/functions/is-null-or-undefined.function';
import {
  convertDateForBackend,
  parseDateFromBackend,
  parseDateFromBackendWithoutTimezoneOffset,
  parseDurationFromBackend
} from '@app/functions/time-converter.function';
import { environment } from '@environment';
import { Observable } from 'rxjs';
import { map } from 'rxjs/operators';

@Injectable({
  providedIn: 'root'
})
export class TasksRequestsService {
  protected baseUrl: string = `${environment.apiPrefix}/Tasks`;

  constructor(protected httpClient: HttpClient) {}

  public getDetail(taskId: string): Observable<TaskDetailModel> {
    return this.httpClient.get<TaskDetailModel>(`${this.baseUrl}/${taskId}/detail`).pipe(
      map(task => {
        task.taskDuration = parseDurationFromBackend(task.taskDuration);
        task.stageMarkDuration = parseDurationFromBackend(task.stageMarkDuration);
        return task;
      })
    );
  }

  public getHistory(taskId: string): Observable<TaskDetailHistoryItemModel[]> {
    return this.httpClient.get<TaskDetailHistoryItemModel[]>(`${this.baseUrl}/${taskId}/history`).pipe(
      map(historyItems =>
        historyItems.map(historyItem => {
          historyItem.date = parseDateFromBackendWithoutTimezoneOffset(historyItem.date);
          return historyItem;
        })
      )
    );
  }

  public put(taskId: string, task: TaskUpdateModel): Observable<void> {
    return this.httpClient.put<void>(`${this.baseUrl}/${taskId}`, {
      ...task,
      startDate: convertDateForBackend(task.duration.start),
      endDate: convertDateForBackend(task.duration.end)
    });
  }

  public delete(taskId: string): Observable<void> {
    return this.httpClient.delete<void>(`${this.baseUrl}/${taskId}`);
  }

  public getIterations(taskId: string): Observable<ChecklistIterationShortModel[]> {
    return this.httpClient.get<ChecklistIterationShortModel[]>(`${this.baseUrl}/${taskId}/iterations`).pipe(
      map(iterations =>
        iterations.map(iteration => {
          iteration.dateRange.start = parseDateFromBackend(iteration.dateRange.start);
          if (!isNullOrUndefined(iteration.dateRange.end)) {
            iteration.dateRange.end = parseDateFromBackend(iteration.dateRange.end);
          }
          return iteration;
        })
      )
    );
  }

  public getDates(taskId: string, userTaskId?: string): Observable<TaskDatesModel> {
    const queryParams: string = combineQueryParams({
      userTaskId
    });
    return this.httpClient.get<TaskDatesModel>(`${this.baseUrl}/${taskId}/dates${queryParams}`);
  }
}
