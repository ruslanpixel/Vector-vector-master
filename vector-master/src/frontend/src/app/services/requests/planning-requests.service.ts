import { HttpClient, HttpParams, HttpResponse } from '@angular/common/http';
import { Injectable } from '@angular/core';
import {
  Duration,
  PlanningExcelReportMode,
  PlanningFilterModel,
  PlanningServiceTasksModel,
  PlanningTimeFundModel
} from '@app/declarations';
import { PerformerTeamModel } from '@app/declarations/models/performer-team.model';
import { PlanningModel } from '@app/declarations/models/planning.model';
import { httpResponseBlobToFile } from '@app/functions';
import { convertDateForBackend } from '@app/functions/time-converter.function';
import { environment } from '@environment';
import { Observable } from 'rxjs';
import { map } from 'rxjs/operators';

@Injectable({
  providedIn: 'root'
})
export class PlanningRequestsService {
  private readonly baseUrl: string = `${environment.apiPrefix}/Planning`;

  constructor(private readonly httpClient: HttpClient) {}

  public getAvailableUsers(stageMarkId: string, duration: Duration): Observable<PerformerTeamModel[]> {
    const params: HttpParams = new HttpParams()
      .append('stageMarkId', stageMarkId)
      .append('from', convertDateForBackend(duration.start))
      .append('to', convertDateForBackend(duration.end));
    return this.httpClient.get<PerformerTeamModel[]>(`${this.baseUrl}/available-users`, { params });
  }

  public getTimeFund(from: Date, to: Date): Observable<PlanningTimeFundModel> {
    const params: HttpParams = new HttpParams()
      .append('from', convertDateForBackend(from))
      .append('to', convertDateForBackend(to));
    return this.httpClient.get<PlanningTimeFundModel>(`${this.baseUrl}/time-fund`, { params });
  }

  public getServiceTasks(from: Date, to: Date): Observable<PlanningServiceTasksModel> {
    const params: HttpParams = new HttpParams()
      .append('from', convertDateForBackend(from))
      .append('to', convertDateForBackend(to));
    return this.httpClient.get<PlanningServiceTasksModel>(`${this.baseUrl}/service-tasks`, { params });
  }

  public getPlanning(filterData: PlanningFilterModel): Observable<PlanningModel> {
    return this.post(filterData);
  }

  public getExcelReport(mode: PlanningExcelReportMode, filter: PlanningFilterModel): Observable<File> {
    return this.postExcelReport(mode, filter);
  }

  private post(filterData: PlanningFilterModel): Observable<PlanningModel> {
    return this.httpClient.post<PlanningModel>(this.baseUrl, {
      ...filterData,
      duration: {
        start: convertDateForBackend(filterData.duration.start),
        end: convertDateForBackend(filterData.duration.end)
      }
    });
  }

  private postExcelReport(mode: PlanningExcelReportMode, filter: PlanningFilterModel): Observable<File> {
    const params: HttpParams = new HttpParams().append('mode', mode.toString());
    return this.httpClient
      .post(
        `${this.baseUrl}/excel-report`,
        {
          ...filter,
          duration: {
            start: convertDateForBackend(filter.duration.start),
            end: convertDateForBackend(filter.duration.end)
          }
        },
        {
          observe: 'response',
          responseType: 'blob',
          params
        }
      )
      .pipe(map((response: HttpResponse<Blob>) => httpResponseBlobToFile(response)));
  }
}
