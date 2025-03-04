import { Injectable } from '@angular/core';
import { BehaviorSubject, Observable } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class LayoutLoaderService {
  private readonly isVisible$: BehaviorSubject<boolean> = new BehaviorSubject(false);
  public readonly isLoaderVisible$: Observable<boolean> = this.isVisible$;

  public showLoader(): void {
    this.isVisible$.next(true);
  }

  public hideLoader(): void {
    this.isVisible$.next(false);
  }

  public setLoaderState(isVisible: boolean): void {
    this.isVisible$.next(isVisible);
  }
}
