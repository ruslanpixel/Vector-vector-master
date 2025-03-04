import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { TeamModel } from '@app/declarations';
import { TeamShortModel } from '@app/declarations/models/team-short.model';
import { environment } from '@environment';
import { Observable } from 'rxjs';

@Injectable({ providedIn: 'root' })
export class TeamsRequestsService {
  protected baseUrl: string = `${environment.apiPrefix}/Teams`;

  constructor(protected http: HttpClient) {}

  public getAllShort(): Observable<TeamShortModel[]> {
    return this.http.get<TeamShortModel[]>(`${this.baseUrl}`);
  }

  public post(team: TeamShortModel): Observable<TeamShortModel> {
    return this.http.post<TeamShortModel>(`${this.baseUrl}`, team);
  }

  public get(teamId: string): Observable<TeamModel> {
    return this.http.get<TeamModel>(`${this.baseUrl}/${teamId}`);
  }

  public put(team: TeamShortModel): Observable<void> {
    return this.http.put<void>(`${this.baseUrl}/${team.id}`, team);
  }

  public getUsers(teamId: string): Observable<string[]> {
    return this.http.get<string[]>(`${this.baseUrl}/${teamId}/users`);
  }

  public putUsers(teamId: string, userIds: string[]): Observable<TeamModel> {
    return this.http.put<TeamModel>(`${this.baseUrl}/${teamId}/users`, userIds);
  }
}
