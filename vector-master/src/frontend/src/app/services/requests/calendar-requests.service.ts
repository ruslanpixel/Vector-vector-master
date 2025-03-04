import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { CalendarSchemeModel, ExCalendarDayModel } from '@app/declarations';
import { dateClearTime } from '@app/functions';
import { convertDateForBackend, parseDateFromBackend } from '@app/functions/time-converter.function';
import { environment } from '@environment';
import { Observable } from 'rxjs';
import { map } from 'rxjs/operators';

@Injectable({
  providedIn: 'root'
})
export class CalendarRequestsService {
  protected baseUrl: string = `${environment.apiPrefix}/Calendar`;

  constructor(protected http: HttpClient) {}

  public getScheme(): Observable<CalendarSchemeModel> {
    return this.http.get<CalendarSchemeModel>(`${this.baseUrl}/scheme`);
  }

  public postScheme(scheme: CalendarSchemeModel): Observable<void> {
    return this.http.post<void>(`${this.baseUrl}/scheme`, scheme);
  }

  public getExSpecialDates(): Observable<ExCalendarDayModel[]> {
    return this.http.get<ExCalendarDayModel[]>(`${this.baseUrl}/ex-special-dates`).pipe(
      map(models =>
        models.map(model => ({
          ...model,
          date: parseDateFromBackend(model.date)
        }))
      )
    );
  }

  public postExSpecialDates(exSpecialDay: ExCalendarDayModel): Observable<void> {
    return this.http.post<void>(`${this.baseUrl}/ex-special-dates`, {
      ...exSpecialDay,
      date: convertDateForBackend(dateClearTime(exSpecialDay.date))
    });
  }
}
