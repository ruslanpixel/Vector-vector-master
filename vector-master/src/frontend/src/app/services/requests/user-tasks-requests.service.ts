import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { ActualTimeMultipleModel, DateKeyValueModel, PlannedTimeMultipleModel } from '@app/declarations';
import { ChangeMultipleDayStatusModel } from '@app/declarations/models/change-multiple-day-status.model';
import { ChangeUserTaskStatusModel } from '@app/declarations/models/change-user-task-status.model';
import { convertDateForBackend } from '@app/functions/time-converter.function';
import { environment } from '@environment';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class UserTasksRequestsService {
  private readonly baseUrl: string = `${environment.apiPrefix}/UserTasks`;

  constructor(private readonly httpClient: HttpClient) {}

  public postPlannedTimeMultiple(plannedTime: PlannedTimeMultipleModel): Observable<void> {
    const days: string[] = [];
    for (const date of plannedTime.days) {
      days.push(convertDateForBackend(date));
    }
    return this.httpClient.post<void>(`${this.baseUrl}/multiple-planned-time`, {
      ...plannedTime,
      days: plannedTime.days.map(convertDateForBackend)
    });
  }

  public postActualTimeMultiple(actualTime: ActualTimeMultipleModel): Observable<void> {
    const days: string[] = [];
    for (const date of actualTime.days) {
      days.push(convertDateForBackend(date));
    }
    return this.httpClient.post<void>(`${this.baseUrl}/multiple-actual-time`, {
      ...actualTime,
      days
    });
  }

  public postMultipleStatus(changeMultipleDayStatus: ChangeMultipleDayStatusModel): Observable<void> {
    const days: string[] = changeMultipleDayStatus.days.map(day => convertDateForBackend(day));
    return this.httpClient.post<void>(`${this.baseUrl}/multiple-status`, {
      ...changeMultipleDayStatus,
      status: changeMultipleDayStatus.status.toString(),
      days
    });
  }

  public postStatus(changeUserTaskStatus: ChangeUserTaskStatusModel): Observable<void> {
    return this.httpClient.post<void>(`${this.baseUrl}/status`, changeUserTaskStatus);
  }

  public getAvailableActualTime(userId: string, date: Date): Observable<number> {
    const params: HttpParams = new HttpParams().append('userId', userId).append('date', convertDateForBackend(date));
    return this.httpClient.get<number>(`${this.baseUrl}/available-actual-time`, { params });
  }

  public getAvailablePlannedTimeForDates(userId: string, dates: Date[]): Observable<DateKeyValueModel[]> {
    return this.postAvailablePlannedTime(userId, dates);
  }

  private postAvailablePlannedTime(userId: string, dates: Date[]): Observable<DateKeyValueModel[]> {
    return this.httpClient.post<DateKeyValueModel[]>(`${this.baseUrl}/available-planned-time`, {
      userId,
      dates: dates.map((date: Date) => convertDateForBackend(date))
    });
  }
}
