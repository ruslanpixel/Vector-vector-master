import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { UserSettingModel } from '@app/declarations';
import { environment } from '@environment';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class UserSettingsRequestsService {
  private readonly baseUrl: string = `${environment.apiPrefix}/UserSettings`;

  constructor(private readonly httpClient: HttpClient) {}

  public get(userSettingKey: string): Observable<UserSettingModel> {
    return this.httpClient.get<UserSettingModel>(`${this.baseUrl}/${userSettingKey}`);
  }

  public put(userSettingKey: string, userSetting: UserSettingModel): Observable<void> {
    return this.httpClient.put<void>(`${this.baseUrl}/${userSettingKey}`, userSetting);
  }

  public getAll(): Observable<UserSettingModel[]> {
    return this.httpClient.get<UserSettingModel[]>(`${this.baseUrl}`);
  }
}
