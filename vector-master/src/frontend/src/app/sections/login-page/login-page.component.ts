import { HttpErrorResponse } from '@angular/common/http';
import { ChangeDetectionStrategy, Component, OnInit, ViewEncapsulation } from '@angular/core';
import { FormControl, FormGroup, Validators } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { ProviderModel } from '@app/declarations';
import { DrawersService } from '@app/features/drawer/services/drawers.service';
import { ModalsService } from '@app/features/modal/services/modals.service';
import { ToastsService } from '@app/features/toast/services/toasts.service';
import { isNullOrUndefined } from '@app/functions';
import { ProvidersRequestsService } from '@app/services';
import { AuthService } from '@meistersoft/auth-client';
import { DropdownItem } from '@meistersoft/pupakit';
import { Store } from '@ngxs/store';
import { StateResetAll } from 'ngxs-reset-plugin';
import { BehaviorSubject, Observable } from 'rxjs';
import { map, shareReplay, take } from 'rxjs/operators';

@Component({
  selector: 'app-login-page',
  templateUrl: './login-page.component.html',
  styleUrls: ['./login-page.component.scss'],
  encapsulation: ViewEncapsulation.Emulated,
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class LoginPageComponent implements OnInit {
  public readonly isLoading$: BehaviorSubject<boolean> = new BehaviorSubject(false);
  public readonly errorMessage$: BehaviorSubject<string> = new BehaviorSubject('');

  public readonly form: FormGroup = new FormGroup({
    providerId: new FormControl(),
    username: new FormControl('', Validators.required),
    password: new FormControl('', Validators.required)
  });

  public readonly ldapProviders$: Observable<ProviderModel[]> = this.providersRequestsService
    .getProviders()
    .pipe(shareReplay(1));

  public readonly defaultLdapProviderId$: Observable<string> = this.ldapProviders$.pipe(
    map((ldapProviders: ProviderModel[]) => {
      const target: ProviderModel = ldapProviders.find((ldapProvider: ProviderModel) => ldapProvider.isDefault);
      return isNullOrUndefined(target) ? ldapProviders[0].id : target.id;
    })
  );

  public readonly selectOptions$: Observable<DropdownItem<string>[]> = this.ldapProviders$.pipe(
    map((ldapProviders: ProviderModel[]) =>
      ldapProviders.map((ldapProvider: ProviderModel) => ({
        data: ldapProvider.id,
        caption: ldapProvider.name
      }))
    )
  );

  constructor(
    private readonly store: Store,
    private readonly providersRequestsService: ProvidersRequestsService,
    private readonly activatedRoute: ActivatedRoute,
    private readonly authService: AuthService,
    private readonly router: Router,
    private readonly toastsService: ToastsService,
    private readonly modalsService: ModalsService,
    private readonly drawersService: DrawersService
  ) {
    this.store.dispatch(new StateResetAll());
    this.toastsService.closeAll();
    this.modalsService.closeAll();
    this.drawersService.closeAll();
  }

  public ngOnInit(): void {
    this.setDefaultProviderId();
  }

  public submitHandler(event: Event): void {
    event.preventDefault();
    this.errorMessage$.next('');
    this.isLoading$.next(true);

    this.authService.login(this.form.value, true).subscribe({
      next: (): void => {
        this.router.navigateByUrl(this.getNavigationUrl());
      },
      error: (error: HttpErrorResponse): void => {
        this.errorMessage$.next(this.getErrorMessage(error.status));
        this.isLoading$.next(false);
      }
    });
  }

  private setDefaultProviderId(): void {
    this.defaultLdapProviderId$
      .pipe(take(1))
      .subscribe((providerId: string) => this.form.get('providerId').setValue(providerId));
  }

  private getNavigationUrl(): string {
    const returnUrl: string = this.activatedRoute.snapshot.queryParams.returnUrl;
    return isNullOrUndefined(returnUrl) ? '/' : returnUrl;
  }

  private getErrorMessage(status: number): string {
    switch (status) {
      case 401:
        return 'Неправильный логин/пароль';

      case 403:
        return 'У пользователя нет прав доступа';

      case 500:
      case 502:
        return 'Сервер временно недоступен';
      default:
        return 'Что-то пошло не так';
    }
  }
}
