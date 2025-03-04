import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { CreateDateCommentModel, DateCommentListModel, DateCommentModel } from '@app/declarations';
import { convertDateForBackend, parseDateFromBackend } from '@app/functions';
import { environment } from '@environment';
import { Observable } from 'rxjs';
import { map } from 'rxjs/operators';

@Injectable({ providedIn: 'root' })
export class DateCommentsRequestsService {
  private readonly baseUrl: string = `${environment.apiPrefix}/DateComments`;

  constructor(private readonly httpClient: HttpClient) {}

  public getCommentsForDate(userTaskId: string, date: Date): Observable<DateCommentListModel[]> {
    return this.get(userTaskId, date);
  }

  public createCommentForDate(createDateCommentData: CreateDateCommentModel): Observable<DateCommentModel> {
    return this.post(createDateCommentData);
  }

  private get(userTaskId: string, date: Date): Observable<DateCommentListModel[]> {
    const params: HttpParams = new HttpParams({
      fromObject: {
        userTaskId,
        date: convertDateForBackend(date)
      }
    });
    return this.httpClient
      .get<DateCommentListModel[]>(this.baseUrl, { params })
      .pipe(
        map((comments: DateCommentListModel[]) =>
          comments.map((comment: DateCommentListModel) => ({
            ...comment,
            createdDate: parseDateFromBackend(comment.createdDate, false)
          }))
        )
      );
  }

  private post(createDateCommentData: CreateDateCommentModel): Observable<DateCommentModel> {
    return this.httpClient
      .post<DateCommentModel>(this.baseUrl, {
        ...createDateCommentData,
        date: convertDateForBackend(createDateCommentData.date)
      })
      .pipe(
        map((comment: DateCommentModel) => ({
          ...comment,
          createdDate: parseDateFromBackend(comment.createdDate, false)
        }))
      );
  }
}
