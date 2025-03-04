import { Injectable } from '@angular/core';
import { ToastRef } from '@app/declarations/classes/common';
import { BehaviorSubject } from 'rxjs';
import { take } from 'rxjs/operators';

@Injectable({
  providedIn: 'root'
})
export class ToastRefsService {
  public readonly toastRefs$: BehaviorSubject<Map<string, ToastRef>> = new BehaviorSubject(new Map<string, ToastRef>());

  public addToastRef(toastId: string, toastRef: ToastRef): void {
    this.toastRefs$.pipe(take(1)).subscribe((toastRefs: Map<string, ToastRef>) => {
      toastRefs.set(toastId, toastRef);
      this.toastRefs$.next(toastRefs);
    });
  }

  public deleteToastRef(toastId: string): void {
    this.toastRefs$.pipe(take(1)).subscribe((toastRefsMap: Map<string, ToastRef>) => {
      toastRefsMap.delete(toastId);
      this.toastRefs$.next(toastRefsMap);
    });
  }
}
