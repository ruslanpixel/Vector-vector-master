import { Injectable } from '@angular/core';
import { MarkOldModel } from '@app/declarations/models/mark-old.model';
import { MarksRequestsService } from '@app/services/requests/marks-requests.service';
import { from, Observable, Subject } from 'rxjs';
import { first, repeatWhen, shareReplay, switchMap } from 'rxjs/operators';

@Injectable({ providedIn: 'root' })
export class MarksStorageService {
  private readonly refresh$: Subject<void> = new Subject();

  public readonly marks$: Observable<MarkOldModel[]>;

  constructor(private readonly marksRequestsService: MarksRequestsService) {
    this.marks$ = this.marksRequestsService.getAll().pipe(
      repeatWhen(() => this.refresh$),
      shareReplay(1)
    );
  }

  public getMarkById(id: string): Observable<MarkOldModel> {
    return this.marks$.pipe(
      first(),
      switchMap(marks => from(marks)),
      first(mark => mark.id === id)
    );
  }

  public refresh(): void {
    this.refresh$.next();
  }
}
