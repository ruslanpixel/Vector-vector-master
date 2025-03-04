import { HttpClient, HttpParams, HttpResponse } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Duration, PlanningReportFilterModel, ReportDataModel, ReportLegendModel } from '@app/declarations';
import { httpResponseBlobToFile } from '@app/functions';
import { convertDateForBackend, parseDateFromBackend } from '@app/functions/time-converter.function';
import { environment } from '@environment';
import { Observable } from 'rxjs';
import { map } from 'rxjs/operators';

@Injectable({
  providedIn: 'root'
})
export class PlanningReportRequestsService {
  private readonly baseUrl: string = `${environment.apiPrefix}/PlanningReport`;

  constructor(private readonly httpClient: HttpClient) {}

  public getReportLegend(): Observable<ReportLegendModel[]> {
    return this.httpClient.get<ReportLegendModel[]>(`${this.baseUrl}/legend`);
  }

  public getReportData(duration: Duration): Observable<ReportDataModel[]> {
    const params: HttpParams = new HttpParams()
      .append('from', convertDateForBackend(duration.start))
      .append('to', convertDateForBackend(duration.end));

    return this.httpClient
      .get<ReportDataModel[]>(`${this.baseUrl}/data`, { params })
      .pipe(
        map(models =>
          models.map(model => ({
            ...model,
            days: model.days.map(day => {
              return {
                ...day,
                date: parseDateFromBackend(day.date)
              };
            })
          }))
        )
      );
  }

  public getExcelReport(duration: Duration, filter: PlanningReportFilterModel): Observable<File> {
    return this.postExcelReport(duration, filter);
  }

  private postExcelReport(duration: Duration, filter: PlanningReportFilterModel): Observable<File> {
    const params: HttpParams = new HttpParams()
      .append('from', convertDateForBackend(duration.start))
      .append('to', convertDateForBackend(duration.end));

    return this.httpClient
      .post(`${this.baseUrl}/excel-report`, filter, {
        observe: 'response',
        responseType: 'blob',
        params
      })
      .pipe(map((response: HttpResponse<Blob>) => httpResponseBlobToFile(response)));
  }
}
