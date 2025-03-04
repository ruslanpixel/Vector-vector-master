import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { ContactModel } from '@app/declarations/models/contact.model';
import { environment } from '@environment';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class ContactsRequestsService {
  private readonly baseUrl: string = `${environment.apiPrefix}/Contacts`;

  constructor(private readonly http: HttpClient) {}

  public getAll(): Observable<ContactModel[]> {
    return this.http.get<ContactModel[]>(this.baseUrl);
  }

  public post(contract: ContactModel): Observable<ContactModel> {
    return this.http.post<ContactModel>(this.baseUrl, contract);
  }

  public put(id: string, contract: ContactModel): Observable<ContactModel> {
    return this.http.put<ContactModel>(`${this.baseUrl}/${id}`, contract);
  }

  public delete(id: string): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/${id}`);
  }
}
