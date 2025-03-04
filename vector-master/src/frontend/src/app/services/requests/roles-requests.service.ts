import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { RoleModel } from '@app/declarations';
import { environment } from '@environment';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class RolesRequestsService {
  protected baseUrl: string = `${environment.apiPrefix}/Roles`;

  constructor(protected http: HttpClient) {}

  public getAll(): Observable<RoleModel[]> {
    return this.http.get<RoleModel[]>(`${this.baseUrl}`);
  }

  public post(role: RoleModel): Observable<RoleModel> {
    return this.http.post<RoleModel>(`${this.baseUrl}`, role);
  }

  public put(role: RoleModel): Observable<void> {
    return this.http.put<void>(`${this.baseUrl}/${role.id}`, role);
  }

  public delete(roleId: string): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/${roleId}`);
  }

  public postAssignUser(roleId: string, userId: string): Observable<void> {
    return this.http.post<void>(`${this.baseUrl}/${roleId}/assign-user/${userId}`, {});
  }

  public postUnassignUser(roleId: string, userId: string): Observable<void> {
    return this.http.post<void>(`${this.baseUrl}/${roleId}/unassign-user/${userId}`, {});
  }
}
