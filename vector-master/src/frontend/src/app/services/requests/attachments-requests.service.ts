import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { environment } from '@environment';
import { Observable } from 'rxjs';
import { map } from 'rxjs/operators';

@Injectable({
  providedIn: 'root'
})
export class AttachmentsRequestsService {
  private readonly baseUrl: string = `${environment.apiPrefix}/Attachments`;

  constructor(private readonly http: HttpClient) {}

  public download(attachmentId: string): Observable<string> {
    return this.http
      .get(`${this.baseUrl}/${attachmentId}/download`, {
        responseType: 'blob'
      })
      .pipe(map(res => URL.createObjectURL(res)));
  }
}
