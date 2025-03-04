import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { MarkParameterModel } from '@app/declarations';
import { environment } from '@environment';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class MarkParametersRequestsService {
  private readonly baseUrl: string = `${environment.apiPrefix}/markparameters`;
  constructor(private readonly httpClient: HttpClient) {}

  public post(markParameter: MarkParameterModel): Observable<MarkParameterModel> {
    return this.httpClient.post<MarkParameterModel>(`${this.baseUrl}`, markParameter);
  }

  public postEnabled(markParameterId: string, markId: string, isEnabled: boolean): Observable<void> {
    return this.httpClient.post<void>(`${this.baseUrl}/${markParameterId}/enabled`, {
      markId,
      isEnabled
    });
  }

  public put(markParameterId: string, markParameter: MarkParameterModel, resetValues: boolean): Observable<void> {
    const params: HttpParams = new HttpParams().append('resetValues', resetValues.toString());
    return this.httpClient.put<void>(`${this.baseUrl}/${markParameterId}`, markParameter, { params });
  }

  public delete(markParameterId: string): Observable<void> {
    return this.httpClient.delete<void>(`${this.baseUrl}/${markParameterId}`);
  }
}
