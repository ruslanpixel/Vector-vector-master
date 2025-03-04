import { ChangeDetectionStrategy, Component, OnDestroy, ViewEncapsulation } from '@angular/core';
import { AbstractControl, AsyncValidatorFn, FormControl, FormGroup, Validators } from '@angular/forms';
import { VOID } from '@app/constants';
import {
  ConfirmModalData,
  CurrentUserRoleModel,
  DefaultPage,
  PermissionModel,
  PermissionName,
  PermissionType,
  RoleModel
} from '@app/declarations';
import { ModalsService } from '@app/features/modal/services/modals.service';
import {
  distinctUntilSerializedChanged,
  filterNotNil,
  filterTruthy,
  getFormattedTranslationKey,
  getPermissionString,
  isFakeId,
  isNullOrUndefined,
  mapToVoid,
  sortByProperty
} from '@app/functions';
import { ConfirmModalComponent } from '@app/modals';
import { CurrentRoleActions, CurrentRoleState, CurrentUserState, RolesState } from '@app/stores';
import { DropdownItem } from '@meistersoft/pupakit';
import { TranslateService } from '@ngx-translate/core';
import { Store } from '@ngxs/store';
import { combineLatest, Observable, of, Subscription } from 'rxjs';
import { map, shareReplay, startWith, switchMap, take, withLatestFrom } from 'rxjs/operators';

@Component({
  selector: 'app-role-editor',
  templateUrl: './role-editor.component.html',
  styleUrls: ['./role-editor.component.scss'],
  encapsulation: ViewEncapsulation.Emulated,
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class RoleEditorComponent implements OnDestroy {
  private readonly onLangChange$: Observable<void> = this.translateService.onLangChange.pipe(
    startWith(VOID),
    mapToVoid()
  );

  private readonly roles$: Observable<RoleModel[]> = this.store.select(RolesState);
  private readonly translatedRoles$: Observable<RoleModel[]> = this.roles$.pipe(
    map((roles: RoleModel[]) =>
      roles.map((role: RoleModel) => {
        return {
          ...role,
          name: role.isPredefined
            ? this.translateService.instant(getFormattedTranslationKey(`USER_ROLE.${role.name}`))
            : role.name
        };
      })
    ),
    shareReplay(1)
  );

  private readonly currentRole$: Observable<RoleModel> = this.store
    .select(CurrentRoleState)
    .pipe(filterNotNil(), shareReplay(1));

  public readonly isPredefined$: Observable<boolean> = this.currentRole$.pipe(
    map((role: RoleModel) => role.isPredefined),
    shareReplay(1)
  );

  public readonly canEdit$: Observable<boolean> = combineLatest([
    this.store.select(
      CurrentUserState.hasTargetPermission(getPermissionString(PermissionName.Roles, PermissionType.Edit))
    ),
    this.store.select(CurrentUserState.roles()),
    this.currentRole$
  ]).pipe(
    map(([hasRolesEditPermission, currentUserRoles, curretnRole]: [boolean, CurrentUserRoleModel[], RoleModel]) => {
      const currentRoleIsNew: boolean = isFakeId(curretnRole.id);
      const currentUserHasCurrentRole: boolean =
        !currentRoleIsNew &&
        currentUserRoles.some((currentUserRole: CurrentUserRoleModel) => currentUserRole.id === curretnRole.id);
      return hasRolesEditPermission && !currentUserHasCurrentRole && !curretnRole.isPredefined;
    })
  );

  public readonly baseRoleControl: FormControl = new FormControl();

  public readonly form: FormGroup = new FormGroup({
    name: new FormControl('', [], [this.getNameValidator()]),
    defaultPage: new FormControl(),
    permissions: new FormControl([], [Validators.required])
  });

  public pageSelectOptions$: Observable<DropdownItem<DefaultPage>[]> = this.onLangChange$.pipe(
    map(() => {
      const items: DropdownItem<DefaultPage>[] = Array.from(Object.values(DefaultPage)).map(
        (defaultPage: DefaultPage) => {
          return {
            data: defaultPage,
            caption: this.translateService.instant(getFormattedTranslationKey(`DEFAULT_PAGE.${defaultPage}`))
          };
        }
      );
      return sortByProperty(items, ['caption']);
    })
  );

  public roleSelectOptions$: Observable<DropdownItem<PermissionModel[]>[]> = combineLatest([
    this.currentRole$,
    this.translatedRoles$,
    this.onLangChange$
  ]).pipe(
    map(([currentRole, roles]: [RoleModel, RoleModel[], void]) => {
      const items: DropdownItem<PermissionModel[]>[] = roles.reduce(
        (result: DropdownItem<PermissionModel[]>[], role: RoleModel) => {
          if (role.id === currentRole.id) {
            return result;
          }

          result.push({
            data: role.permissions,
            caption: role.name
          });
          return result;
        },
        []
      );
      const sortedItems: DropdownItem<PermissionModel[]>[] = sortByProperty(items, ['caption']);
      return [{ data: null, caption: 'Не наследовать' }, ...sortedItems];
    }),
    distinctUntilSerializedChanged()
  );

  private readonly subscription: Subscription = new Subscription();

  constructor(
    private readonly store: Store,
    private readonly translateService: TranslateService,
    private readonly modalsService: ModalsService
  ) {
    this.subscription.add(this.handleCurrentRoleChanges()).add(this.handleBaseRoleControlValueChanges());
  }

  public ngOnDestroy(): void {
    this.subscription.unsubscribe();
  }

  public save(): void {
    const modalResult$: Observable<boolean> = this.modalsService.open<ConfirmModalComponent, ConfirmModalData, boolean>(
      ConfirmModalComponent,
      {
        hasBackdrop: true,
        closeOnBackdropClick: true,
        data: {
          message: 'Сохранить роль?',
          confirmButtonText: 'Сохранить',
          confirmButtonColor: 'alert',
          cancelButtonText: 'Отмена'
        }
      }
    );

    const confirmResult$: Observable<boolean> = this.currentRole$.pipe(
      take(1),
      switchMap((role: RoleModel) => (isFakeId(role.id) ? of(true) : modalResult$)),
      filterTruthy()
    );

    confirmResult$.subscribe(() => {
      this.store.dispatch(new CurrentRoleActions.Save(this.form.value));
    });
  }

  private handleCurrentRoleChanges(): Subscription {
    return combineLatest([this.currentRole$, this.canEdit$, this.onLangChange$]).subscribe(
      ([role, canEdit]: [RoleModel, boolean, void]) => {
        const roleName: string = role.isPredefined
          ? this.translateService.instant(getFormattedTranslationKey(`USER_ROLE.${role.name}`))
          : role.name;

        this.form.setValue({
          name: roleName,
          defaultPage: role.defaultPage,
          permissions: role.permissions
        });

        if (canEdit) {
          this.form.enable();
          return;
        }
        this.form.disable();
      }
    );
  }

  private handleBaseRoleControlValueChanges(): Subscription {
    return this.baseRoleControl.valueChanges.subscribe((permissions: PermissionModel[]) => {
      this.form.get('permissions').setValue(isNullOrUndefined(permissions) ? [] : permissions);
    });
  }

  private getNameValidator(): AsyncValidatorFn {
    return (control: AbstractControl) => {
      const value: string = control.value;
      const trimmedValue: string = value.trim();

      if (trimmedValue === '') {
        return of({ isEmpty: true });
      }

      return this.roles$.pipe(
        take(1),
        withLatestFrom(this.currentRole$),
        map(([roles, currentRole]: [RoleModel[], RoleModel]) => {
          const rolesWithSameName: RoleModel[] = roles.filter((role: RoleModel) => {
            const isNotCurrentRole: boolean = role.name !== currentRole.name;

            if (role.isPredefined) {
              const translatedName: string = this.translateService.instant(
                getFormattedTranslationKey(`USER_ROLE.${role.name}`)
              );
              const isSameName: boolean = translatedName === trimmedValue || role.name === trimmedValue;
              return isSameName && isNotCurrentRole;
            }

            return role.name === trimmedValue && isNotCurrentRole;
          });

          const sameNameExists: boolean = rolesWithSameName.length > 0;
          return sameNameExists ? { sameNameExists: true } : null;
        })
      );
    };
  }
}
