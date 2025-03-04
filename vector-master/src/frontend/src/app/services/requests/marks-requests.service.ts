import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import {
  CheckListModel,
  LaborPredictionCheckModel,
  MarkDetailModel,
  MarkFormulaDataModel,
  MarkModel,
  MarkOldModel,
  MarkParameterModel,
  PartMarkModel,
  TemplateTask
} from '@app/declarations';
import { environment } from '@environment';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class MarksRequestsService {
  private readonly baseUrl: string = `${environment.apiPrefix}/Marks`;

  constructor(private readonly httpClient: HttpClient) {}

  public getAll(): Observable<MarkOldModel[]> {
    return this.httpClient.get<MarkOldModel[]>(this.baseUrl);
  }

  public get(id: string): Observable<MarkDetailModel> {
    return this.httpClient.get<MarkDetailModel>(`${this.baseUrl}/${id}`);
  }

  public post(mark: MarkModel): Observable<MarkModel> {
    return this.httpClient.post<MarkModel>(this.baseUrl, mark);
  }

  public put(markId: string, mark: MarkModel): Observable<MarkModel> {
    return this.httpClient.put<MarkModel>(`${this.baseUrl}/${markId}`, mark);
  }

  public delete(id: string): Observable<void> {
    return this.httpClient.delete<void>(`${this.baseUrl}/${id}`);
  }

  public putTemplateTasksOrder(id: string, order: string[]): Observable<void> {
    return this.httpClient.put<void>(`${this.baseUrl}/${id}/template-tasks-order`, order);
  }

  public postTemplateTasksFromFile(id: string, file: File): Observable<TemplateTask[]> {
    const formData: FormData = new FormData();
    formData.append('file', file);
    return this.httpClient.post<TemplateTask[]>(`${this.baseUrl}/${id}/template-tasks-from-file`, formData);
  }

  public putCheckList(id: string, item: CheckListModel): Observable<void> {
    return this.httpClient.put<void>(`${this.baseUrl}/${id}/check-list`, item);
  }

  public postChecklistFromFile(id: string, file: File): Observable<CheckListModel> {
    const formData: FormData = new FormData();
    formData.append('file', file);
    return this.httpClient.post<CheckListModel>(`${this.baseUrl}/${id}/check-list-from-file`, formData);
  }

  public getEditable(id: string): Observable<boolean> {
    return this.httpClient.get<boolean>(`${this.baseUrl}/${id}/editable`);
  }

  public addPartMark(markId: string): Observable<PartMarkModel> {
    return this.httpClient.post<PartMarkModel>(`${this.baseUrl}/${markId}/part`, {});
  }

  public deleteLastPartMark(markId: string): Observable<void> {
    return this.httpClient.delete<void>(`${this.baseUrl}/${markId}/part`);
  }

  public getParameters(markId: string): Observable<MarkParameterModel[]> {
    return this.httpClient.get<MarkParameterModel[]>(`${this.baseUrl}/${markId}/parameters`);
  }

  public getFormula(markOrPartMarkId: string): Observable<MarkFormulaDataModel> {
    return this.httpClient.get<MarkFormulaDataModel>(`${this.baseUrl}/${markOrPartMarkId}/formula-data`);
  }

  public putFormula(markId: string, formula: string): Observable<void> {
    return this.httpClient.put<void>(`${this.baseUrl}/${markId}/formula`, {
      formula
    });
  }

  public putFormulaEnabled(markId: string, isEnabled: boolean): Observable<void> {
    return this.httpClient.put<void>(`${this.baseUrl}/${markId}/formula/enabled`, {
      isEnabled
    });
  }
  public postCheck(markId: string): Observable<LaborPredictionCheckModel> {
    return this.httpClient.post<LaborPredictionCheckModel>(`${this.baseUrl}/${markId}/check`, {});
  }
}
