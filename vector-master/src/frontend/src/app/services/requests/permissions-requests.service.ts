import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { PermissionModel } from '@app/declarations';
import { environment } from '@environment';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class PermissionsRequestsService {
  private readonly baseUrl: string = `${environment.apiPrefix}/Permissions`;

  constructor(private readonly httpClient: HttpClient) {}

  public getAll(): Observable<PermissionModel[]> {
    return this.httpClient.get<PermissionModel[]>(this.baseUrl);
  }
}
