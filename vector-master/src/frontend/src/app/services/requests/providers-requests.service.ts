import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { ProviderModel } from '@app/declarations/models/provider.model';
import { environment } from '@environment';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class ProvidersRequestsService {
  protected baseUrl: string = `${environment.apiPrefix}/Auth`;

  constructor(protected http: HttpClient) {}

  public getProviders(): Observable<ProviderModel[]> {
    return this.http.get<ProviderModel[]>(`${this.baseUrl}/providers`);
  }
}
