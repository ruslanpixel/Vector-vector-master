import { Injectable } from '@angular/core';
import { notNil } from '@app/functions/rxjs-operators/not-nil';
import { Observable } from 'rxjs';
import { distinctUntilChanged, shareReplay } from 'rxjs/operators';

import { SettingsRequestsService } from './requests/settings-requests.service';

@Injectable({
  providedIn: 'root'
})
export class SettingsStorageService {
  public readonly vat$: Observable<number> = this.settingsRequestsService
    .getVat()
    .pipe(notNil(), distinctUntilChanged(), shareReplay(1));

  constructor(private readonly settingsRequestsService: SettingsRequestsService) {}
}
