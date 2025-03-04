import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { CurrentUserModel } from '@app/declarations';
import { environment } from '@environment';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class AuthRequestsService {
  protected baseUrl: string = `${environment.apiPrefix}/Auth`;

  constructor(protected httpClient: HttpClient) {}

  public getCurrentUser(): Observable<CurrentUserModel> {
    return this.httpClient.get<CurrentUserModel>(`${this.baseUrl}/current-user`);
  }
}
