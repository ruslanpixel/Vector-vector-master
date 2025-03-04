import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { TemplateTask } from '@app/declarations/models/template-task.model';
import { environment } from '@environment';
import { Observable } from 'rxjs';

@Injectable({ providedIn: 'root' })
export class TemplateTasksRequestsService {
  protected baseUrl: string = `${environment.apiPrefix}/TemplateTasks`;

  constructor(private readonly http: HttpClient) {}

  public post(model: TemplateTask): Observable<TemplateTask> {
    return this.http.post<TemplateTask>(`${this.baseUrl}`, model);
  }

  public put(id: string, model: TemplateTask): Observable<void> {
    return this.http.put<void>(`${this.baseUrl}/${id}`, model);
  }

  public delete(id: string): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/${id}`);
  }
}
