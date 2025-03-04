import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { DocumentInfoModel } from '@app/declarations';
import { environment } from '@environment';
import { Observable } from 'rxjs';

export interface BlobFile {
  type: string;
  data: Blob;
}

@Injectable({
  providedIn: 'root'
})
export class DocumentsRequestsService {
  protected baseUrl: string = `${environment.apiPrefix}/Documents`;

  constructor(protected httpClient: HttpClient) {}

  public getBlobFile(documentId: string): Observable<Blob> {
    return this.httpClient.get(`${this.baseUrl}/${documentId}/file`, {
      responseType: 'blob'
    });
  }

  public postFile(file: FormData | File): Observable<DocumentInfoModel> {
    let preparedFormData: FormData;
    if (file instanceof File) {
      preparedFormData = new FormData();
      preparedFormData.append('File', file, file.name);
    }
    if (file instanceof FormData) {
      preparedFormData = file;
    }

    return this.httpClient.post<DocumentInfoModel>(`${this.baseUrl}/file`, preparedFormData);
  }

  public delete(documentId: string): Observable<void> {
    return this.httpClient.delete<void>(`${this.baseUrl}/${documentId}`);
  }
}
