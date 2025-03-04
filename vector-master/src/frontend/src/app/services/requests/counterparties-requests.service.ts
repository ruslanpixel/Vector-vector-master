import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { DomSanitizer, SafeUrl } from '@angular/platform-browser';
import { CounterPartModel, ImageResizeOptionEnum, QueryParameterInterface } from '@app/declarations';
import { combineQueryParams } from '@app/functions';
import { environment } from '@environment';
import { Observable } from 'rxjs';
import { map } from 'rxjs/operators';

const IMAGE_PARAMS: QueryParameterInterface = {
  Width: 140,
  Height: 163,
  ResizeOption: ImageResizeOptionEnum.AddBackgroundStripes,
  BackgroundColor: '#ffffff'
};

@Injectable({
  providedIn: 'root'
})
export class CounterPartiesRequestsService {
  protected baseUrl: string = `${environment.apiPrefix}/Counterparties`;

  constructor(protected http: HttpClient, private readonly sanitizer: DomSanitizer) {}

  public getAll(): Observable<CounterPartModel[]> {
    return this.http.get<CounterPartModel[]>(this.baseUrl);
  }

  public getImage(counterpartyId: string): Observable<SafeUrl> {
    return this.http
      .get(`${this.baseUrl}/${counterpartyId}/image${combineQueryParams(IMAGE_PARAMS)}`, {
        responseType: 'blob'
      })
      .pipe(
        map((responce: Blob) => {
          return this.sanitizer.bypassSecurityTrustUrl(URL.createObjectURL(responce));
        })
      );
  }

  public putImage(counterpartyId: string, file: File): Observable<void> {
    const formData: FormData = new FormData();
    formData.append('file', file);
    return this.http.put<void>(`${this.baseUrl}/${counterpartyId}/image`, formData);
  }

  public deleteImage(counterpartyId: string): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/${counterpartyId}/image`);
  }
}
