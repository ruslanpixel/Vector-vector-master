import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { ExpenseModel, ExpensesPaginationQueryParamsInterface } from '@app/declarations';
import { combineQueryParams } from '@app/functions';
import { environment } from '@environment';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class ExpensesRequestsService {
  protected baseUrl: string = `${environment.apiPrefix}/Expenses`;

  constructor(protected http: HttpClient) {}

  public getAll(params?: ExpensesPaginationQueryParamsInterface): Observable<ExpenseModel[]> {
    return this.http.get<ExpenseModel[]>(`${this.baseUrl}${combineQueryParams(params)}`);
  }

  public post(expense: Partial<ExpenseModel>, stageId: string): Observable<ExpenseModel> {
    return this.http.post<ExpenseModel>(`${this.baseUrl}?stageId=${stageId}`, expense);
  }

  public put(expense: ExpenseModel): Observable<void> {
    return this.http.put<void>(`${this.baseUrl}/${expense.id}`, expense);
  }

  public delete(expenseId: string): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/${expenseId}`);
  }

  public postAttachDocuments(expenseId: string, ...documentIds: string[]): Observable<void> {
    return this.http.post<void>(`${this.baseUrl}/${expenseId}/attach-documents`, documentIds);
  }

  public postDetachDocuments(incomeId: string, ...documentIds: string[]): Observable<void> {
    return this.http.post<void>(`${this.baseUrl}/${incomeId}/detach-documents`, documentIds);
  }
}
