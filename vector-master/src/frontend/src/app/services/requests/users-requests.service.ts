import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { UserShortModel } from '@app/declarations';
import { environment } from '@environment';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class UsersRequestsService {
  protected baseUrl: string = `${environment.apiPrefix}/Users`;

  constructor(protected http: HttpClient) {}

  public getAllShort(): Observable<UserShortModel[]> {
    return this.http.get<UserShortModel[]>(`${this.baseUrl}`);
  }
}
