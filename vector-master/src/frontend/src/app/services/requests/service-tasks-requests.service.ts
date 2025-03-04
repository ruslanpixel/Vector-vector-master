import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { DateKeyValueModel, ServiceTaskModel, ServiceTaskTimeModel } from '@app/declarations';
import { convertDateForBackend } from '@app/functions';
import { environment } from '@environment';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class ServiceTasksRequestsService {
  protected baseUrl: string = `${environment.apiPrefix}/ServiceTasks`;

  constructor(protected httpClient: HttpClient) {}

  public getServiceTasks(): Observable<ServiceTaskModel[]> {
    return this.httpClient.get<ServiceTaskModel[]>(`${this.baseUrl}`);
  }

  public postServiceTask(serviceTask: Partial<ServiceTaskModel>): Observable<ServiceTaskModel> {
    return this.httpClient.post<ServiceTaskModel>(`${this.baseUrl}`, serviceTask);
  }

  public putServiceTask(serviceTask: ServiceTaskModel): Observable<void> {
    return this.httpClient.put<void>(`${this.baseUrl}/${serviceTask.id}`, serviceTask);
  }

  public deleteServiceTask(serviceTaskId: string): Observable<void> {
    return this.httpClient.delete<void>(`${this.baseUrl}/${serviceTaskId}`);
  }

  public postTime(time: ServiceTaskTimeModel): Observable<void> {
    const dates: string[] = [];
    for (const date of time.dates) {
      dates.push(convertDateForBackend(date));
    }
    return this.httpClient.post<void>(`${this.baseUrl}/time`, {
      ...time,
      dates
    });
  }

  public getAvailableTimeForDates(userId: string, dates: Date[]): Observable<DateKeyValueModel[]> {
    return this.postAvailableTime(userId, dates);
  }

  private postAvailableTime(userId: string, dates: Date[]): Observable<DateKeyValueModel[]> {
    return this.httpClient.post<DateKeyValueModel[]>(`${this.baseUrl}/available-time`, {
      userId,
      dates: dates.map((date: Date) => convertDateForBackend(date))
    });
  }
}
