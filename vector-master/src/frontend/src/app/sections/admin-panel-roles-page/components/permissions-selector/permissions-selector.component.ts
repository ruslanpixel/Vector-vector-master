import { ChangeDetectionStrategy, Component, forwardRef, Host, OnDestroy, ViewEncapsulation } from '@angular/core';
import { ControlValueAccessor, FormArray, FormControl, NG_VALUE_ACCESSOR } from '@angular/forms';
import { PERMISSION_GROUPS } from '@app/constants';
import { PermissionGroup, PermissionModel, PermissionName } from '@app/declarations';
import { distinctUntilSerializedChanged, isNullOrUndefined } from '@app/functions';
import { BehaviorSubject, Subscription } from 'rxjs';
import { filter } from 'rxjs/operators';

import { RoleEditorComponent } from '../role-editor/role-editor.component';

@Component({
  selector: 'app-permissions-selector',
  templateUrl: './permissions-selector.component.html',
  styleUrls: ['./permissions-selector.component.scss'],
  encapsulation: ViewEncapsulation.Emulated,
  changeDetection: ChangeDetectionStrategy.OnPush,
  providers: [
    {
      provide: NG_VALUE_ACCESSOR,
      useExisting: forwardRef(() => PermissionsSelectorComponent),
      multi: true
    }
  ]
})
export class PermissionsSelectorComponent implements OnDestroy, ControlValueAccessor {
  public readonly permissionGroups: PermissionGroup[] = PERMISSION_GROUPS;
  private readonly permissionNames: PermissionName[] = PERMISSION_GROUPS.reduce(
    (result: PermissionName[], permissionGroup: PermissionGroup) => {
      result.push(...permissionGroup.permissionNames);
      return result;
    },
    []
  );

  public readonly formControlsMap: Map<PermissionName, FormControl> = new Map(
    this.permissionNames.map((permissionName: PermissionName) => [permissionName, new FormControl()])
  );

  public readonly formArray: FormArray = new FormArray(Array.from(this.formControlsMap.values()));

  private readonly selectedPermissions$: BehaviorSubject<PermissionModel[]> = new BehaviorSubject([]);

  private onChange: (permissions: PermissionModel[]) => void;

  private readonly subscription: Subscription = new Subscription();

  constructor(@Host() public readonly roleEditor: RoleEditorComponent) {
    this.subscription.add(this.permissionsFormValueChanges()).add(this.handleSelectedPermissionsChanges());
  }

  public ngOnDestroy(): void {
    this.subscription.unsubscribe();
  }

  public writeValue(permissions: PermissionModel[]): void {
    this.selectedPermissions$.next(permissions);
  }

  public registerOnChange(fn: (permissions: PermissionModel[]) => void): void {
    this.onChange = fn;
  }

  public registerOnTouched(): void {
    // not implemented
  }

  public setDisabledState(isDisabled: boolean): void {
    if (isDisabled) {
      this.formArray.disable();
      return;
    }
    this.formArray.enable();
  }

  private handleSelectedPermissionsChanges(): Subscription {
    return this.selectedPermissions$.subscribe((permissions: PermissionModel[]) => {
      for (const permissionName of this.permissionNames) {
        const formControl: FormControl = this.formControlsMap.get(permissionName);
        const targetPermissions: PermissionModel[] = permissions.filter(
          (permission: PermissionModel) => permission.name === permissionName
        );
        formControl.setValue(targetPermissions);
      }
    });
  }

  private permissionsFormValueChanges(): Subscription {
    return this.formArray.valueChanges
      .pipe(
        distinctUntilSerializedChanged(),
        filter(() => !isNullOrUndefined(this.onChange))
      )
      .subscribe((permissionLists: PermissionModel[][]) => {
        const permissions: PermissionModel[] = permissionLists.reduce(
          (result: PermissionModel[], permissionList: PermissionModel[]) => {
            result.push(...permissionList);
            return result;
          },
          []
        );

        this.onChange(permissions);
      });
  }
}
