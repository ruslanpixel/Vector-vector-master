import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { TaskModel } from '@app/declarations';
import { CreateMarkTaskModel } from '@app/declarations/models/create-mark-task.model';
import { environment } from '@environment';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class MarkTasksRequestsService {
  private readonly baseUrl: string = `${environment.apiPrefix}/MarkTasks`;

  constructor(private readonly http: HttpClient) {}

  public post(stageMarkId: string, task: CreateMarkTaskModel): Observable<TaskModel> {
    return this.http.post<TaskModel>(this.baseUrl, {
      stageMarkId,
      ...task
    });
  }
}
