import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { environment } from '@environment';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class SettingsRequestsService {
  protected baseUrl: string = `${environment.apiPrefix}/Settings`;

  constructor(protected http: HttpClient) {}

  public getVat(): Observable<number> {
    return this.http.get<number>(`${this.baseUrl}/vat`);
  }

  public putVat(vat: number): Observable<void> {
    return this.http.put<void>(`${this.baseUrl}/vat`, { vat });
  }
}
