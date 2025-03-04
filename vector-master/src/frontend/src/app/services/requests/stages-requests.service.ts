import { HttpClient, HttpResponse } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { DocumentInfoModel, PaginationQueryParamsInterface, StageModel } from '@app/declarations';
import { CreateMarkOnStageModel } from '@app/declarations/models/create-mark-on-stage.model';
import { MarkWithTasksModel } from '@app/declarations/models/mark-with-tasks.model';
import { StageEconomicDataModel } from '@app/declarations/models/stage-economic-data.model';
import { WorkingGroupFilterModel } from '@app/declarations/models/working-group-filter.model';
import { WorkingGroupTeamModel } from '@app/declarations/models/working-group.model';
import { combineQueryParams, httpResponseBlobToFile } from '@app/functions';
import { isNullOrUndefined } from '@app/functions/is-null-or-undefined.function';
import { convertDateForBackend, parseDateFromBackend } from '@app/functions/time-converter.function';
import { environment } from '@environment';
import { Observable } from 'rxjs';
import { map } from 'rxjs/operators';

@Injectable({
  providedIn: 'root'
})
export class StagesRequestsService {
  protected baseUrl: string = `${environment.apiPrefix}/Stages`;

  constructor(protected http: HttpClient) {}

  public post(stage: Partial<StageModel>, projectId: string, parentStageId?: string): Observable<StageModel> {
    let params: { projectId: string; parentStageId?: string } = { projectId };
    if (!isNullOrUndefined(parentStageId)) {
      params = { projectId, parentStageId };
    }
    return this.http.post<StageModel>(
      `${this.baseUrl}`,
      {
        ...stage,
        startDate: convertDateForBackend(stage.startDate),
        endDate: convertDateForBackend(stage.endDate)
      },
      {
        params
      }
    );
  }

  public get(stageId: string): Observable<StageModel> {
    return this.http.get<StageModel>(`${this.baseUrl}/${stageId}`);
  }

  public put(stage: StageModel): Observable<void> {
    return this.http.put<void>(`${this.baseUrl}/${stage.id}`, {
      ...stage,
      startDate: convertDateForBackend(stage.startDate),
      endDate: convertDateForBackend(stage.endDate)
    });
  }

  public getDocuments(stageId: string, params?: PaginationQueryParamsInterface): Observable<DocumentInfoModel[]> {
    return this.http.get<DocumentInfoModel[]>(`${this.baseUrl}/${stageId}/documents${combineQueryParams(params)}`);
  }

  public postAttachDocuments(stageId: string, ...documentIds: string[]): Observable<DocumentInfoModel[]> {
    return this.http.post<DocumentInfoModel[]>(`${this.baseUrl}/${stageId}/attach-documents`, documentIds);
  }

  public delete(stageId: string): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/${stageId}`);
  }

  public getEconomicData(stageId: string): Observable<StageEconomicDataModel> {
    return this.http.get<StageEconomicDataModel>(`${this.baseUrl}/${stageId}/economic-data`);
  }

  public getWorkingGroupByMarks(stageId: string): Observable<MarkWithTasksModel[]> {
    return this.http.get<MarkWithTasksModel[]>(`${this.baseUrl}/${stageId}/working-group-by-marks`).pipe(
      map(marks =>
        marks.map(mark => {
          mark.dateRange.start = parseDateFromBackend(mark.dateRange.start);
          mark.dateRange.end = parseDateFromBackend(mark.dateRange.end);
          if (!isNullOrUndefined(mark.largestChildrenPeriod)) {
            mark.largestChildrenPeriod.start = parseDateFromBackend(mark.largestChildrenPeriod.start);
            mark.largestChildrenPeriod.end = parseDateFromBackend(mark.largestChildrenPeriod.end);
          }
          return mark;
        })
      )
    );
  }

  public getWorkingGroupByMarksExcelReport(stageId: string, filter: WorkingGroupFilterModel): Observable<File> {
    return this.postWorkingGroupByMarksExcelReport(stageId, filter);
  }

  public getWorkingGroupByTeams(stageId: string): Observable<WorkingGroupTeamModel[]> {
    return this.http.get<WorkingGroupTeamModel[]>(`${this.baseUrl}/${stageId}/working-group-by-teams`);
  }

  public postMarks(stageId: string, stageMarks: CreateMarkOnStageModel[]): Observable<CreateMarkOnStageModel[]> {
    return this.http.post<CreateMarkOnStageModel[]>(`${this.baseUrl}/${stageId}/marks`, stageMarks);
  }

  private postWorkingGroupByMarksExcelReport(stageId: string, filter: WorkingGroupFilterModel): Observable<File> {
    return this.http
      .post(`${this.baseUrl}/${stageId}/working-group-by-marks/excel-report`, filter, {
        observe: 'response',
        responseType: 'blob'
      })
      .pipe(map((response: HttpResponse<Blob>) => httpResponseBlobToFile(response)));
  }
}
