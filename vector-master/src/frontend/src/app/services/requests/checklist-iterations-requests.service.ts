import { HttpClient, HttpHeaders } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { ChecklistIterationCheckStatus } from '@app/declarations/enums/checklist-iteration-check-status.enum';
import { ChecklistIterationModel } from '@app/declarations/models/checklist-iteration.model';
import { environment } from '@environment';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class ChecklistIterationsRequestsService {
  private readonly baseUrl: string = `${environment.apiPrefix}/Iterations`;

  constructor(private readonly http: HttpClient) {}

  public get(iterationId: string): Observable<ChecklistIterationModel> {
    return this.http.get<ChecklistIterationModel>(`${this.baseUrl}/${iterationId}`);
  }

  public postApproving(iterationId: string, status: ChecklistIterationCheckStatus): Observable<void> {
    return this.http.post<void>(`${this.baseUrl}/${iterationId}/approving`, `\"${status}\"`, {
      headers: new HttpHeaders({
        'Content-Type': 'application/json'
      })
    });
  }

  public postChecklistItem(iterationId: string, index: number, value: boolean): Observable<void> {
    return this.http.post<void>(`${this.baseUrl}/${iterationId}/check-list-item`, {
      index,
      value
    });
  }
}
