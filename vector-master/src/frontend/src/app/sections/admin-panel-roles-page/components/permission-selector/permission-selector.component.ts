import {
  ChangeDetectionStrategy,
  Component,
  forwardRef,
  Host,
  Input,
  OnDestroy,
  OnInit,
  ViewEncapsulation
} from '@angular/core';
import { ControlValueAccessor, FormControl, FormGroup, NG_VALUE_ACCESSOR, Validators } from '@angular/forms';
import { DEFAULT_PERMISSION_RULE_TYPES, PERMISSION_RULES } from '@app/constants';
import { PermissionModel, PermissionName, PermissionRule, PermissionRuleType, PermissionType } from '@app/declarations';
import { distinctUntilSerializedChanged, filterTruthy, isNullOrUndefined } from '@app/functions';
import { PermissionsState } from '@app/stores';
import { Store } from '@ngxs/store';
import { BehaviorSubject, Observable, Subscription } from 'rxjs';
import { distinctUntilChanged, filter, map, shareReplay, startWith, take, withLatestFrom } from 'rxjs/operators';

import { PermissionsSelectorComponent } from '../permissions-selector/permissions-selector.component';

interface PermissionForm {
  type: PermissionType;
  options: PermissionType[];
}

@Component({
  selector: 'app-permission-selector',
  templateUrl: './permission-selector.component.html',
  styleUrls: ['./permission-selector.component.scss'],
  encapsulation: ViewEncapsulation.Emulated,
  changeDetection: ChangeDetectionStrategy.OnPush,
  providers: [
    {
      provide: NG_VALUE_ACCESSOR,
      useExisting: forwardRef(() => PermissionSelectorComponent),
      multi: true
    }
  ]
})
export class PermissionSelectorComponent implements ControlValueAccessor, OnInit, OnDestroy {
  @Input() public permissionName: PermissionName;

  private readonly canSelect$: Observable<boolean> = this.permissionsSelector.roleEditor.form
    .get('permissions')
    .valueChanges.pipe(
      distinctUntilSerializedChanged(),
      startWith(this.permissionsSelector.roleEditor.form.get('permissions').value),
      map((permisisons: PermissionModel[]) => {
        const permissionRule: PermissionRule = PERMISSION_RULES.get(this.permissionName);

        if (isNullOrUndefined(permissionRule)) {
          return true;
        }

        const requiredPermissionNames: PermissionName[] = permissionRule.requiredPermissionNames;

        return requiredPermissionNames.every((requiredPermissionName: PermissionName) =>
          permisisons.some((permission: PermissionModel) => permission.name === requiredPermissionName)
        );
      }),
      distinctUntilChanged(),
      shareReplay(1)
    );

  public readonly permissions$: Observable<PermissionModel[]> = this.store.select(PermissionsState);

  public readonly form: FormGroup = new FormGroup({
    type: new FormControl(PermissionType.None),
    options: new FormControl([])
  });

  public ruleTypes: PermissionRuleType[];

  private readonly selectedPermissions$: BehaviorSubject<PermissionModel[]> = new BehaviorSubject([]);
  public readonly currentRuleTypeOptions$: Observable<PermissionType[]> = this.form.get('type').valueChanges.pipe(
    map((permissionType: PermissionType) => {
      const targetRuleType: PermissionRuleType = this.ruleTypes.find(
        (ruleType: PermissionRuleType) => ruleType.type === permissionType
      );
      return targetRuleType.options;
    })
  );

  private onChange: (permissions: PermissionModel[]) => void;

  private readonly subscription: Subscription = new Subscription();

  constructor(
    @Host() private readonly permissionsSelector: PermissionsSelectorComponent,
    private readonly store: Store
  ) {}

  public ngOnInit(): void {
    this.ruleTypes = this.getPermissionRuleTypes();
    this.subscription
      .add(this.handleFormValueChanged())
      .add(this.handleTypeValueChanges())
      .add(this.handleSelectedPermissionTypesChanges())
      .add(this.handleCanSelectChanges());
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
      this.form.disable({ emitEvent: false });
      return;
    }
    this.canSelect$.pipe(take(1), filterTruthy()).subscribe(() => this.form.enable({ emitEvent: false }));
  }

  private getPermissionRuleTypes(): PermissionRuleType[] {
    const permissionRule: PermissionRule = PERMISSION_RULES.get(this.permissionName);
    const ruleTypes: PermissionRuleType[] = isNullOrUndefined(permissionRule)
      ? DEFAULT_PERMISSION_RULE_TYPES
      : permissionRule.types;

    return [
      {
        type: PermissionType.None,
        additionalTypes: [],
        options: [],
        explanation: ''
      },
      ...ruleTypes
    ];
  }

  private handleTypeValueChanges(): Subscription {
    return this.form
      .get('type')
      .valueChanges.pipe(distinctUntilChanged())
      .subscribe((type: PermissionType) => {
        this.form.get('options').setValue([], { emitEvent: false });
        const permissionRuleType: PermissionRuleType = this.ruleTypes.find(
          (ruleType: PermissionRuleType) => ruleType.type === type
        );
        if (permissionRuleType.options.length > 0) {
          this.form.get('options').setValidators(Validators.required);
          return;
        }
        this.form.get('options').setValidators([]);
      });
  }

  private handleSelectedPermissionTypesChanges(): Subscription {
    return this.selectedPermissions$.subscribe((permissions: PermissionModel[]) => {
      const selectedPermissionTypes: PermissionType[] = permissions.map(
        (permission: PermissionModel) => permission.type
      );

      let selectedRuleType: PermissionRuleType = null;

      for (const ruleType of this.ruleTypes) {
        if (selectedPermissionTypes.includes(ruleType.type)) {
          selectedRuleType = ruleType;
          continue;
        }

        if (
          ruleType.options.some((ruleTypeOption: PermissionType) => selectedPermissionTypes.includes(ruleTypeOption))
        ) {
          selectedRuleType = ruleType;
          continue;
        }
      }

      if (isNullOrUndefined(selectedRuleType)) {
        this.form.setValue(
          {
            type: PermissionType.None,
            options: []
          },
          { emitEvent: false }
        );
        return;
      }

      const selectedOptions: PermissionType[] = selectedRuleType.options.filter((option: PermissionType) =>
        selectedPermissionTypes.includes(option)
      );

      this.form.setValue(
        {
          type: selectedRuleType.type,
          options: selectedOptions
        },
        { emitEvent: false }
      );
    });
  }

  private handleFormValueChanged(): Subscription {
    return this.form.valueChanges
      .pipe(
        distinctUntilSerializedChanged(),
        filter(
          (value: PermissionForm) =>
            !isNullOrUndefined(value.type) && !isNullOrUndefined(value.options) && !isNullOrUndefined(this.onChange)
        ),
        withLatestFrom(this.permissions$)
      )
      .subscribe(([value, permissions]: [PermissionForm, PermissionModel[]]) => {
        if (value.type === PermissionType.None) {
          this.onChange([]);
          return;
        }

        const targetRuleType: PermissionRuleType = this.ruleTypes.find(
          (ruleType: PermissionRuleType) => ruleType.type === value.type
        );

        const permissionTypes: PermissionType[] = [value.type, ...value.options, ...targetRuleType.additionalTypes];
        const targetPermissions: PermissionModel[] = permissions.filter(
          (permission: PermissionModel) =>
            permission.name === this.permissionName && permissionTypes.includes(permission.type)
        );
        this.onChange(targetPermissions);
      });
  }

  private handleCanSelectChanges(): Subscription {
    return this.canSelect$.subscribe((canSelected: boolean) => {
      if (canSelected) {
        this.form.enable({ emitEvent: false });
        return;
      }
      this.form.get('type').setValue(PermissionType.None, { emitEvent: false });
      this.form.disable({ emitEvent: false });
    });
  }
}
