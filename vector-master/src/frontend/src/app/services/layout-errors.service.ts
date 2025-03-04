import { Injectable, OnDestroy } from '@angular/core';
import { NavigationEnd, ResolveStart, Router, RouterEvent } from '@angular/router';
import { LayoutError } from '@app/declarations';
import { filterNotNil, isNullOrUndefined } from '@app/functions';
import { BehaviorSubject, Observable, Subscription } from 'rxjs';
import { filter, switchMap, take, tap } from 'rxjs/operators';

@Injectable({
  providedIn: 'root'
})
export class LayoutErrorsService implements OnDestroy {
  private readonly errorState$: BehaviorSubject<LayoutError> = new BehaviorSubject(null);

  public readonly error$: Observable<LayoutError> = this.errorState$;
  private lastUrl: string;

  private readonly subscription: Subscription = new Subscription();

  constructor(private readonly router: Router) {
    this.subscription.add(this.handleRouterEventsChanges());
  }

  public ngOnDestroy(): void {
    this.subscription.unsubscribe();
  }

  public setError(error: LayoutError): void {
    this.errorState$.next(error);
  }

  public setForbiddenError(): void {
    this.errorState$.next({
      text: 'Недостаточно прав для просмотра',
      iconName: 'lock-closed',
      iconColor: 'error'
    });
  }

  private handleRouterEventsChanges(): Subscription {
    return this.router.events
      .pipe(
        tap((event: RouterEvent) => {
          if (event instanceof ResolveStart && isNullOrUndefined(this.lastUrl)) {
            this.lastUrl = event.url;
          }
        }),
        filter((event: RouterEvent) => event instanceof NavigationEnd && event.url !== this.lastUrl),
        switchMap(() => this.error$.pipe(take(1))),
        filterNotNil()
      )
      .subscribe(() => {
        this.lastUrl = null;
        this.setError(null);
      });
  }
}
