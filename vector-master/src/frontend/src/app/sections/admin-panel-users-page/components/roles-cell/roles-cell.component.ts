import { ChangeDetectionStrategy, Component, Input, OnDestroy, OnInit } from '@angular/core';
import { FormControl } from '@angular/forms';
import { AdminUsersTableRowData, CurrentUserModel, PermissionName, PermissionType, RoleModel } from '@app/declarations';
import { getFormattedTranslationKey, getPermissionString, isNullOrUndefined, sortByProperty } from '@app/functions';
import { AlertService } from '@app/services';
import { FormatTranslationKeyPipe } from '@app/shared/pipes';
import { CurrentUserState, UsersActions } from '@app/stores';
import { SelectOption } from '@meistersoft/pupakit/internal/api';
import { TranslatePipe, TranslateService } from '@ngx-translate/core';
import { Store } from '@ngxs/store';
import { Observable, Subscription } from 'rxjs';
import { pairwise } from 'rxjs/operators';

@Component({
  selector: 'app-roles-cell',
  templateUrl: './roles-cell.component.html',
  styleUrls: ['./roles-cell.component.scss'],
  changeDetection: ChangeDetectionStrategy.OnPush,
  providers: [TranslatePipe, FormatTranslationKeyPipe]
})
export class RolesCellComponent implements OnInit, OnDestroy {
  @Input() public rowData: AdminUsersTableRowData;
  @Input() public allRoles: RoleModel[];

  public get currentUserRoles(): RoleModel[] {
    return this.allRoles.reduce((result: RoleModel[], role: RoleModel) => {
      const foundRole: RoleModel = this.rowData.roles.find((userRole: RoleModel) => userRole.id === role.id);
      if (!isNullOrUndefined(foundRole)) {
        result.push(foundRole);
      }
      return result;
    }, []);
  }

  public readonly hasUsersEditPermission$: Observable<boolean> = this.store.select(
    CurrentUserState.hasTargetPermission(getPermissionString(PermissionName.Users, PermissionType.Edit))
  );

  public rolesFormControl: FormControl = new FormControl([]);

  public selectOptions: SelectOption[];

  private readonly subscription: Subscription = new Subscription();

  constructor(
    private readonly translateService: TranslateService,
    private readonly store: Store,
    private readonly alertService: AlertService
  ) {}
  public ngOnInit(): void {
    this.subscription.add(this.handleUserRolesValueChanges());
    this.setSelectOptions();
    this.setCurrentUserRoles();
  }

  public ngOnDestroy(): void {
    this.subscription.unsubscribe();
  }

  public getRoleNameList(): string {
    return this.currentUserRoles
      .map((role: RoleModel) =>
        role.isPredefined
          ? this.translateService.instant(`USER_ROLE.${getFormattedTranslationKey(role.name)}`)
          : role.name
      )
      .join(', ');
  }

  private setCurrentUserRoles(): void {
    this.rolesFormControl.setValue(this.currentUserRoles.map((role: RoleModel) => role.id));
  }

  private setSelectOptions(): void {
    const selectOption: SelectOption[] = this.allRoles.map((role: RoleModel) => {
      const roleName: string = role.isPredefined
        ? this.translateService.instant(`USER_ROLE.${getFormattedTranslationKey(role.name)}`)
        : role.name;
      return {
        value: role.id,
        caption: roleName
      };
    });
    this.selectOptions = sortByProperty(selectOption, ['caption']);
  }

  private handleUserRolesValueChanges(): Subscription {
    const userId: string = this.rowData.id;
    return this.rolesFormControl.valueChanges
      .pipe(pairwise())
      .subscribe(([previousRoleIds, newRoleIds]: [string[], string[]]) => {
        const isDetachingRoles: boolean = previousRoleIds.length > newRoleIds.length;
        const isAttachingRoles: boolean = previousRoleIds.length < newRoleIds.length;

        if (isDetachingRoles) {
          this.detachRole(previousRoleIds, newRoleIds, userId);
        }

        if (isAttachingRoles) {
          this.attachRole(previousRoleIds, newRoleIds, userId);
        }
      });
  }

  private detachRole(previousRoleIds: string[], newRoleIds: string[], userId: string): void {
    this.store.selectOnce(CurrentUserState).subscribe((currentUser: CurrentUserModel) => {
      if (currentUser.id === userId) {
        this.alertService.error('Нельзя снять с себя роль');
        this.rolesFormControl.setValue(previousRoleIds);
        return;
      }

      const roleIdsToDetach: string[] = previousRoleIds.filter(
        (prevRoleId: string) => !newRoleIds.includes(prevRoleId)
      );

      roleIdsToDetach.forEach((roleId: string) => {
        const currentRole: RoleModel = this.allRoles.find((role: RoleModel) => roleId === role.id);
        this.store.dispatch(new UsersActions.DetachRole(userId, currentRole));
      });
    });
  }

  private attachRole(previousRoleIds: string[], newRoleIds: string[], userId: string): void {
    const roleIdsToAttach: string[] = newRoleIds.filter((newRoleId: string) => !previousRoleIds.includes(newRoleId));

    roleIdsToAttach.forEach((roleId: string) => {
      const currentRole: RoleModel = this.allRoles.find((role: RoleModel) => roleId === role.id);
      this.store.dispatch(new UsersActions.AttachRole(userId, currentRole));
    });
  }
}
