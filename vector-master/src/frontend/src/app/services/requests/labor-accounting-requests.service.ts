import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { TaskCardsListModel, TimesheetFilterModel } from '@app/declarations';
import { TaskCardInfoModel } from '@app/declarations/models/task-card-info.model';
import { isNullOrUndefined } from '@app/functions';
import { convertDateForBackend } from '@app/functions/time-converter.function';
import { environment } from '@environment';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class LaborAccountingRequestsService {
  private readonly baseUrl: string = `${environment.apiPrefix}/LaborAccounting`;

  constructor(private readonly httpClient: HttpClient) {}

  public getTaskCardInfo(userTaskId: string, date: Date): Observable<TaskCardInfoModel> {
    const params: HttpParams = new HttpParams()
      .append('userTaskId', userTaskId)
      .append('date', convertDateForBackend(date));

    return this.httpClient.get<TaskCardInfoModel>(`${this.baseUrl}/tasks/info`, { params });
  }

  public getTaskCards(filter: TimesheetFilterModel = null): Observable<TaskCardsListModel> {
    return this.postTasks(filter);
  }

  private postTasks(filter: TimesheetFilterModel = null): Observable<TaskCardsListModel> {
    const filterData: any = isNullOrUndefined(filter)
      ? {}
      : {
          projectIds: filter.projectIds.length > 0 ? filter.projectIds : null,
          markIds: filter.markIds.length > 0 ? filter.markIds : null,
          authorIds: filter.authorIds.length > 0 ? filter.authorIds : null,
          duration: isNullOrUndefined(filter.duration)
            ? null
            : {
                start: convertDateForBackend(filter.duration.start),
                end: convertDateForBackend(filter.duration.end)
              }
        };
    return this.httpClient.post<TaskCardsListModel>(`${this.baseUrl}/tasks`, filterData);
  }
}
