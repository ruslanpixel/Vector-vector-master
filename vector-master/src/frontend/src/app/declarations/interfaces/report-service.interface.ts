import { Observable } from 'rxjs';

export interface ReportService {
  getFile(): Observable<File>;
}
