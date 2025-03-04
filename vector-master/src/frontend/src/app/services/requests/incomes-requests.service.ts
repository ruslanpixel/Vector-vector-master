import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import {
  DocumentInfoModel,
  IncomeModel,
  IncomesPaginationQueryParamsInterface,
  PaginationQueryParamsInterface
} from '@app/declarations';
import { combineQueryParams } from '@app/functions';
import { environment } from '@environment';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class IncomesRequestsService {
  protected baseUrl: string = `${environment.apiPrefix}/Incomes`;

  constructor(protected http: HttpClient) {}

  public getAll(params?: IncomesPaginationQueryParamsInterface): Observable<IncomeModel[]> {
    return this.http.get<IncomeModel[]>(`${this.baseUrl}${combineQueryParams(params)}`);
  }

  public post(income: Partial<IncomeModel>, stageId: string): Observable<IncomeModel> {
    const queryParams: string = combineQueryParams({ stageId });
    return this.http.post<IncomeModel>(`${this.baseUrl}${queryParams}`, income);
  }

  public get(incomeId: string): Observable<IncomeModel> {
    return this.http.get<IncomeModel>(`${this.baseUrl}/${incomeId}`);
  }

  public put(income: IncomeModel): Observable<void> {
    return this.http.put<void>(`${this.baseUrl}/${income.id}`, income);
  }

  public delete(incomeId: string): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/${incomeId}`);
  }

  public getDocuments(incomeId: string, params?: PaginationQueryParamsInterface): Observable<DocumentInfoModel[]> {
    return this.http.get<DocumentInfoModel[]>(`${this.baseUrl}/${incomeId}/documents${combineQueryParams(params)}`);
  }

  public postAttachDocuments(incomeId: string, ...documentIds: string[]): Observable<void> {
    return this.http.post<void>(`${this.baseUrl}/${incomeId}/attach-documents`, documentIds);
  }

  public postDetachDocuments(incomeId: string, ...documentIds: string[]): Observable<void> {
    return this.http.post<void>(`${this.baseUrl}/${incomeId}/detach-documents`, documentIds);
  }
}
