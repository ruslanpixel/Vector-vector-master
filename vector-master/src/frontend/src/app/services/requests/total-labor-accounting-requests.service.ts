import { HttpClient, HttpParams, HttpResponse } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Duration } from '@app/declarations/interfaces/duration.interface';
import { httpResponseBlobToFile } from '@app/functions';
import { convertDateForBackend } from '@app/functions/time-converter.function';
import {
  ChartModel,
  ProjectsRowModel,
  TasksRowModel,
  TeamsRowModel,
  UsersRowModel
} from '@app/sections/analytics-section/models/';
import { environment } from '@environment';
import { Observable } from 'rxjs';
import { map } from 'rxjs/operators';

@Injectable({
  providedIn: 'root'
})
export class TotalLaborAccountingRequestsService {
  private readonly baseUrl: string = `${environment.apiPrefix}/TotalLaborAccounting`;

  constructor(private readonly httpClient: HttpClient) {}

  public getProjectsAnalytics(duration: Duration, isOnlyByPeriod: boolean): Observable<ProjectsRowModel[]> {
    const params: HttpParams = new HttpParams()
      .append('from', convertDateForBackend(duration.start))
      .append('to', convertDateForBackend(duration.end))
      .append('isOnlyByPeriod', String(isOnlyByPeriod));
    return this.httpClient.get<ProjectsRowModel[]>(`${this.baseUrl}/projects`, { params });
  }

  public getChart(duration: Duration, isOnlyByPeriod: boolean): Observable<ChartModel[]> {
    const params: HttpParams = new HttpParams()
      .append('from', convertDateForBackend(duration.start))
      .append('to', convertDateForBackend(duration.end))
      .append('isOnlyByPeriod', String(isOnlyByPeriod));
    return this.httpClient.get<ChartModel[]>(`${this.baseUrl}/chart`, { params });
  }

  public getProjectTeams(duration: Duration, projectId: string): Observable<TeamsRowModel[]> {
    const params: HttpParams = new HttpParams()
      .append('from', convertDateForBackend(duration.start))
      .append('to', convertDateForBackend(duration.end));
    return this.httpClient.get<TeamsRowModel[]>(`${this.baseUrl}/projects/${projectId}/teams`, { params });
  }

  public getProjectChart(duration: Duration, projectId: string): Observable<ChartModel[]> {
    const params: HttpParams = new HttpParams()
      .append('from', convertDateForBackend(duration.start))
      .append('to', convertDateForBackend(duration.end));
    return this.httpClient.get<ChartModel[]>(`${this.baseUrl}/projects/${projectId}/chart`, { params });
  }

  public getProjectTeamUsers(duration: Duration, projectId: string, teamId: string): Observable<UsersRowModel[]> {
    const params: HttpParams = new HttpParams()
      .append('from', convertDateForBackend(duration.start))
      .append('to', convertDateForBackend(duration.end));
    return this.httpClient.get<UsersRowModel[]>(`${this.baseUrl}/projects/${projectId}/teams/${teamId}/users`, {
      params
    });
  }

  public getTeams(duration: Duration): Observable<TeamsRowModel[]> {
    const params: HttpParams = new HttpParams()
      .append('from', convertDateForBackend(duration.start))
      .append('to', convertDateForBackend(duration.end));
    return this.httpClient.get<TeamsRowModel[]>(`${this.baseUrl}/teams`, {
      params
    });
  }

  public getTeamChart(duration: Duration, teamId: string): Observable<ChartModel[]> {
    const params: HttpParams = new HttpParams()
      .append('from', convertDateForBackend(duration.start))
      .append('to', convertDateForBackend(duration.end));
    return this.httpClient.get<ChartModel[]>(`${this.baseUrl}/teams/${teamId}/chart`, {
      params
    });
  }

  public getTeamUsers(duration: Duration, teamId: string): Observable<UsersRowModel[]> {
    const params: HttpParams = new HttpParams()
      .append('from', convertDateForBackend(duration.start))
      .append('to', convertDateForBackend(duration.end));
    return this.httpClient.get<UsersRowModel[]>(`${this.baseUrl}/teams/${teamId}/users`, {
      params
    });
  }

  public getTeamUsersUser(duration: Duration, teamId: string, userId: string): Observable<ProjectsRowModel[]> {
    const params: HttpParams = new HttpParams()
      .append('from', convertDateForBackend(duration.start))
      .append('to', convertDateForBackend(duration.end));
    return this.httpClient.get<ProjectsRowModel[]>(`${this.baseUrl}/teams/${teamId}/users/${userId}/projects`, {
      params
    });
  }

  public getProjectTeamUserTasks(
    duration: Duration,
    projectId: string,
    teamId: string,
    userId: string
  ): Observable<TasksRowModel[]> {
    const params: HttpParams = new HttpParams()
      .append('from', convertDateForBackend(duration.start))
      .append('to', convertDateForBackend(duration.end));
    return this.httpClient.get<TasksRowModel[]>(
      `${this.baseUrl}/projects/${projectId}/teams/${teamId}/users/${userId}/tasks`,
      { params }
    );
  }

  public getProjectsExcelReport(duration: Duration, isOnlyByPeriod: boolean): Observable<File> {
    const params: HttpParams = new HttpParams()
      .append('from', convertDateForBackend(duration.start))
      .append('to', convertDateForBackend(duration.end))
      .append('isOnlyByPeriod', String(isOnlyByPeriod));

    return this.httpClient
      .get(`${this.baseUrl}/projects/excel-report`, {
        observe: 'response',
        responseType: 'blob',
        params
      })
      .pipe(map((response: HttpResponse<Blob>) => httpResponseBlobToFile(response)));
  }

  public getProjectTeamsExcelReport(duration: Duration, projectId: string): Observable<File> {
    const params: HttpParams = new HttpParams()
      .append('from', convertDateForBackend(duration.start))
      .append('to', convertDateForBackend(duration.end));

    return this.httpClient
      .get(`${this.baseUrl}/projects/${projectId}/teams/excel-report`, {
        observe: 'response',
        responseType: 'blob',
        params
      })
      .pipe(map((response: HttpResponse<Blob>) => httpResponseBlobToFile(response)));
  }

  public getProjectTeamUsersExcelReport(duration: Duration, projectId: string, teamId: string): Observable<File> {
    const params: HttpParams = new HttpParams()
      .append('from', convertDateForBackend(duration.start))
      .append('to', convertDateForBackend(duration.end));

    return this.httpClient
      .get(`${this.baseUrl}/projects/${projectId}/teams/${teamId}/users/excel-report`, {
        observe: 'response',
        responseType: 'blob',
        params
      })
      .pipe(map((response: HttpResponse<Blob>) => httpResponseBlobToFile(response)));
  }

  public getProjectTeamUserTasksExcelReport(
    duration: Duration,
    projectId: string,
    teamId: string,
    userId: string
  ): Observable<File> {
    const params: HttpParams = new HttpParams()
      .append('from', convertDateForBackend(duration.start))
      .append('to', convertDateForBackend(duration.end));

    return this.httpClient
      .get(`${this.baseUrl}/projects/${projectId}/teams/${teamId}/users/${userId}/tasks/excel-report`, {
        observe: 'response',
        responseType: 'blob',
        params
      })
      .pipe(map((response: HttpResponse<Blob>) => httpResponseBlobToFile(response)));
  }

  public getTeamsExcelReport(duration: Duration): Observable<File> {
    const params: HttpParams = new HttpParams()
      .append('from', convertDateForBackend(duration.start))
      .append('to', convertDateForBackend(duration.end));

    return this.httpClient
      .get(`${this.baseUrl}/teams/excel-report`, {
        observe: 'response',
        responseType: 'blob',
        params
      })
      .pipe(map((response: HttpResponse<Blob>) => httpResponseBlobToFile(response)));
  }

  public getTeamUsersExcelReport(duration: Duration, teamId: string): Observable<File> {
    const params: HttpParams = new HttpParams()
      .append('from', convertDateForBackend(duration.start))
      .append('to', convertDateForBackend(duration.end));

    return this.httpClient
      .get(`${this.baseUrl}/teams/${teamId}/users/excel-report`, {
        observe: 'response',
        responseType: 'blob',
        params
      })
      .pipe(map((response: HttpResponse<Blob>) => httpResponseBlobToFile(response)));
  }

  public getTeamUsersUserExcelReport(duration: Duration, teamId: string, userId: string): Observable<File> {
    const params: HttpParams = new HttpParams()
      .append('from', convertDateForBackend(duration.start))
      .append('to', convertDateForBackend(duration.end));

    return this.httpClient
      .get(`${this.baseUrl}/teams/${teamId}/users/${userId}/projects/excel-report`, {
        observe: 'response',
        responseType: 'blob',
        params
      })
      .pipe(map((response: HttpResponse<Blob>) => httpResponseBlobToFile(response)));
  }
}
