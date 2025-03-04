import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { FolderModel, FolderTreeModel } from '@app/declarations';
import { isNullOrUndefined } from '@app/functions/is-null-or-undefined.function';
import { environment } from '@environment';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class FoldersRequestsService {
  private readonly baseUrl: string = `${environment.apiPrefix}/Folders`;

  constructor(private readonly http: HttpClient) {}

  public post(model: FolderModel): Observable<FolderModel> {
    const url: string = !isNullOrUndefined(model.parentId)
      ? `${this.baseUrl}?parentId=${model.parentId}`
      : this.baseUrl;
    return this.http.post<FolderModel>(url, model);
  }

  public put(model: FolderModel): Observable<FolderModel> {
    return this.http.put<FolderModel>(`${this.baseUrl}/${model.id}`, model);
  }

  public delete(folderId: string): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/${folderId}`);
  }

  public getTree(): Observable<FolderTreeModel[]> {
    return this.http.get<FolderTreeModel[]>(`${this.baseUrl}/tree`);
  }
}
