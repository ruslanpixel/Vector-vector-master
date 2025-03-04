import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { ChecklistComment, ChecklistCommentAttachment } from '@app/declarations';
import { environment } from '@environment';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class ChecklistIterationCommentsRequestsService {
  private readonly baseUrl: string = `${environment.apiPrefix}/iterationcomments`;

  constructor(private readonly http: HttpClient) {}

  public get(commentId: string): Observable<ChecklistComment> {
    return this.http.get<ChecklistComment>(`${this.baseUrl}/${commentId}`);
  }

  public put(commentId: string, text: string): Observable<void> {
    return this.http.put<void>(`${this.baseUrl}/${commentId}`, {
      text
    });
  }

  public delete(commentId: string): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/${commentId}`);
  }

  public post(iterationId: string, text: string): Observable<ChecklistComment> {
    return this.http.post<ChecklistComment>(`${this.baseUrl}`, {
      iterationId,
      text
    });
  }

  public postUploadAttachment(commentId: string, file: File): Observable<ChecklistCommentAttachment> {
    const formData: FormData = new FormData();
    formData.append('file', file);
    return this.http.post<ChecklistCommentAttachment>(`${this.baseUrl}/${commentId}/upload-attachment`, formData);
  }

  public deleteAttachment(commentId: string, attachmentId: string): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/${commentId}/attachments/${attachmentId}`);
  }
}
