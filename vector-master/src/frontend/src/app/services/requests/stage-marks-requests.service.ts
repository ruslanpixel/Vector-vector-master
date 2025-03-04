import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import {
  ParameterValuesModel,
  StageMarkDetailUpdateModel,
  StageMarkParameterValue,
  StageMarkStatus,
  StageMarkStatusModel
} from '@app/declarations';
import { LaborPredictModel } from '@app/declarations/models/labor-predict-model';
import { StageMarkDetailModel } from '@app/declarations/models/stage-mark-detail.model';
import { convertDateForBackend, isNullOrUndefined, parseDateFromBackend } from '@app/functions';
import { environment } from '@environment';
import { Observable } from 'rxjs';
import { map } from 'rxjs/operators';

@Injectable({
  providedIn: 'root'
})
export class StageMarksRequestsService {
  private readonly baseUrl: string = `${environment.apiPrefix}/StageMarks`;

  constructor(private readonly httpClient: HttpClient) {}

  public get(stageMarkId: string): Observable<StageMarkDetailModel> {
    return this.httpClient.get<StageMarkDetailModel>(`${this.baseUrl}/${stageMarkId}`).pipe(
      map((stageMark: StageMarkDetailModel) => {
        return {
          ...stageMark,
          dateRange: {
            start: parseDateFromBackend(stageMark.dateRange.start),
            end: parseDateFromBackend(stageMark.dateRange.end)
          },
          parentDuration: {
            start: parseDateFromBackend(stageMark.parentDuration.start),
            end: parseDateFromBackend(stageMark.parentDuration.end)
          },
          largestChildrenDuration: isNullOrUndefined(stageMark.largestChildrenDuration)
            ? null
            : {
                start: parseDateFromBackend(stageMark.largestChildrenDuration.start),
                end: parseDateFromBackend(stageMark.largestChildrenDuration.end)
              }
        };
      })
    );
  }
  public put(stageMarkId: string, updatedStageMark: StageMarkDetailUpdateModel): Observable<void> {
    return this.httpClient.put<void>(`${this.baseUrl}/${stageMarkId}`, {
      ...updatedStageMark,
      dateRange: {
        start: convertDateForBackend(updatedStageMark.dateRange.start),
        end: convertDateForBackend(updatedStageMark.dateRange.end)
      }
    });
  }

  public delete(stageMarkId: string): Observable<void> {
    return this.httpClient.delete<void>(`${this.baseUrl}/${stageMarkId}`);
  }

  public postStatus(stageMarkId: string, status: StageMarkStatus): Observable<void> {
    const stageMarkStatusForBackend: StageMarkStatusModel = {
      newStageMarkStatus: status
    };
    return this.httpClient.post<void>(`${this.baseUrl}/${stageMarkId}/status`, stageMarkStatusForBackend);
  }

  public putLabor(stageMarkId: string, labor: number): Observable<void> {
    return this.httpClient.put<void>(`${this.baseUrl}/${stageMarkId}/labor`, { labor });
  }

  public getTasksNames(stageMarkId: string): Observable<string[]> {
    return this.httpClient.get<string[]>(`${this.baseUrl}/${stageMarkId}/task-names`);
  }

  public getParameterValues(stageMarkId: string): Observable<ParameterValuesModel> {
    return this.httpClient.get<ParameterValuesModel>(`${this.baseUrl}/${stageMarkId}/parameter-values`);
  }

  public putParameterValues(stageMarkId: string, parameterValues: ParameterValuesModel): Observable<void> {
    return this.httpClient.put<void>(`${this.baseUrl}/${stageMarkId}/parameter-values`, parameterValues);
  }

  public predict(
    markId: string,
    parameterValues: StageMarkParameterValue[],
    stageMarkId: string = null
  ): Observable<LaborPredictModel> {
    return this.httpClient.post<LaborPredictModel>(`${this.baseUrl}/predict`, {
      markId,
      stageMarkId,
      values: parameterValues
    });
  }
}
