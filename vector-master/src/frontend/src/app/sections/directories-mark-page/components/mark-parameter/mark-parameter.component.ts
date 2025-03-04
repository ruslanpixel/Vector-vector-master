import { ChangeDetectionStrategy, Component, Host, Input, OnInit, ViewEncapsulation } from '@angular/core';
import { AbstractControl, FormArray, FormControl, FormGroup, ValidatorFn, Validators } from '@angular/forms';
import { REGEXP_PATTERNS } from '@app/constants';
import { ConfirmModalData, MarkParameterModel, MarkParameterType } from '@app/declarations';
import { ModalsService } from '@app/features/modal/services/modals.service';
import {
  distinctUntilSerializedChanged,
  filterNotNil,
  filterTruthy,
  isFakeId,
  isNullOrUndefined
} from '@app/functions';
import { ConfirmModalComponent } from '@app/modals';
import { CurrentMarkParametersActions } from '@app/stores';
import { DropdownItem } from '@meistersoft/pupakit';
import { Store } from '@ngxs/store';
import { Observable, of, Subscription } from 'rxjs';
import { distinctUntilChanged, filter, take } from 'rxjs/operators';

import { MarkParametersComponent } from '../mark-parameters/mark-parameters.component';

@Component({
  selector: 'app-mark-parameter',
  templateUrl: './mark-parameter.component.html',
  styleUrls: ['./mark-parameter.component.scss'],
  encapsulation: ViewEncapsulation.Emulated,
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class MarkParameterComponent implements OnInit {
  public readonly types: typeof MarkParameterType = MarkParameterType;

  @Input() public parameter: MarkParameterModel;
  @Input() public variableNames: string[];

  public readonly isEditable$: Observable<boolean> = this.host.isEditable$;

  public get isExpanded(): boolean {
    return this.host.isParameterExpanded(this.parameter.id);
  }

  public get hasFakeId(): boolean {
    return isFakeId(this.parameter.id);
  }

  public get currentType(): MarkParameterType {
    return this.form.get('type').value;
  }

  public get availableValuesFormArray(): FormArray {
    const control: AbstractControl = this.form.get('availableValues');
    if (control instanceof FormArray) {
      return control;
    }
    return null;
  }

  public readonly form: FormGroup = new FormGroup({
    id: new FormControl(''),
    name: new FormControl('', this.getRequiredStringValidator()),
    description: new FormControl(''),
    unit: new FormControl('', this.getRequiredStringValidator()),
    type: new FormControl(''),
    variableName: new FormControl('', [this.getVariableNameValidator(), Validators.required, Validators.maxLength(5)]),
    availableValues: new FormControl(),
    markId: new FormControl(''),
    isEnabled: new FormControl(true)
  });

  public readonly typeOptions: DropdownItem<MarkParameterType>[] = [
    { caption: 'Число', data: MarkParameterType.Number },
    { caption: 'Варианты', data: MarkParameterType.Dictionary }
  ];

  /** @deprecated fix pupa-switcher double emit event and remove */
  private currentEnabled: boolean = true;

  private readonly subscription: Subscription = new Subscription();

  constructor(
    @Host() private readonly host: MarkParametersComponent,
    private readonly modalsService: ModalsService,
    private readonly store: Store
  ) {}

  public ngOnInit(): void {
    this.currentEnabled = this.parameter.isEnabled;
    this.setAvailableValueFieldsByType(this.parameter.type, true);
    this.form.setValue(this.parameter, { emitEvent: false });
    this.subscription.add(this.handleTypeChanges()).add(this.handleAvailableValuesChanges());
  }

  public getTypeCaptionByData(data: MarkParameterType): string {
    const targetOption: DropdownItem<MarkParameterType> = this.typeOptions.find(
      (option: DropdownItem<MarkParameterType>) => option.data === data
    );
    return targetOption.caption;
  }

  public getParameterInputId(suffix: string): string {
    return `i-${this.parameter.id}-${suffix}`;
  }

  public addAvailableValue(): void {
    if (isNullOrUndefined(this.availableValuesFormArray) || this.currentType !== MarkParameterType.Dictionary) {
      return;
    }
    const formFroup: FormGroup = this.createAvailableValueFormGroup();
    this.availableValuesFormArray.push(formFroup);
  }

  public removeAvailableValue(index: number): void {
    if (isNullOrUndefined(this.availableValuesFormArray)) {
      return;
    }
    this.availableValuesFormArray.removeAt(index);
  }

  public toggleExpansion(): void {
    if (this.hasFakeId) {
      this.remove();
    }
    this.host.toggleParameterExpansion(this.parameter.id);
  }

  public remove(): void {
    if (this.hasFakeId) {
      this.store.dispatch(new CurrentMarkParametersActions.Remove(this.parameter.id));
      return;
    }
    const confirmResult$: Observable<boolean> = this.modalsService
      .open<ConfirmModalComponent, ConfirmModalData, boolean>(ConfirmModalComponent, {
        closeOnBackdropClick: true,
        hasBackdrop: true,
        data: {
          message: 'При удалении параметр удалится безвозвратно на всех марках. Удалить?',
          confirmButtonText: 'Удалить',
          confirmButtonColor: 'negative',
          cancelButtonText: 'Отмена'
        }
      })
      .pipe(filterTruthy());

    confirmResult$
      .pipe(take(1))
      .subscribe(() => this.store.dispatch(new CurrentMarkParametersActions.Remove(this.parameter.id)));
  }

  public save(): void {
    const markMarameter: MarkParameterModel = this.form.value;

    const numberParameterConfirmResult$: Observable<boolean> = this.modalsService
      .open<ConfirmModalComponent, ConfirmModalData, boolean>(ConfirmModalComponent, {
        closeOnBackdropClick: true,
        hasBackdrop: true,
        data: {
          message: 'Сбросить значения параметров марки в уже созданных задачах?',
          confirmButtonColor: 'alert',
          confirmButtonText: 'Да',
          cancelButtonText: 'Нет'
        }
      })
      .pipe(filterNotNil());

    const dictionaryParameterConfirmResult$: Observable<boolean> = this.modalsService
      .open<ConfirmModalComponent, ConfirmModalData, boolean>(ConfirmModalComponent, {
        closeOnBackdropClick: true,
        hasBackdrop: true,
        data: {
          message: 'При изменении вариантов значения будут принудительно сброшены',
          confirmButtonColor: 'alert',
          confirmButtonText: 'Продолжить',
          cancelButtonText: 'Отмена'
        }
      })
      .pipe(filterTruthy());

    const confirmResult$: Observable<boolean> =
      this.parameter.type === MarkParameterType.Number && markMarameter.type === this.parameter.type
        ? numberParameterConfirmResult$
        : dictionaryParameterConfirmResult$;

    const resetValues$: Observable<boolean> = this.hasFakeId ? of(false) : confirmResult$;

    resetValues$.subscribe((resetValues: boolean) => {
      this.store.dispatch(new CurrentMarkParametersActions.Save(this.parameter.id, this.form.value, resetValues));
      if (!this.hasFakeId) {
        this.toggleExpansion();
      }
    });
  }

  public setEnabled(isEnabled: boolean): void {
    if (isEnabled === this.currentEnabled) {
      return;
    }
    this.currentEnabled = isEnabled;
    this.store.dispatch(
      new CurrentMarkParametersActions.SetEnabled(this.parameter.id, this.parameter.markId, isEnabled)
    );
  }

  private handleTypeChanges(): Subscription {
    return this.form
      .get('type')
      .valueChanges.pipe(distinctUntilChanged())
      .subscribe((type: MarkParameterType) => this.setAvailableValueFieldsByType(type, false));
  }

  private handleAvailableValuesChanges(): Subscription {
    return this.form
      .get('availableValues')
      .valueChanges.pipe(
        distinctUntilSerializedChanged(),
        filter(() => !isNullOrUndefined(this.availableValuesFormArray))
      )
      .subscribe(() => {
        for (const formGroup of this.availableValuesFormArray.controls) {
          formGroup.get('key').updateValueAndValidity();
          formGroup.get('value').updateValueAndValidity();
        }
      });
  }

  private setAvailableValueFieldsByType(type: MarkParameterType, setFormGroups: boolean): void {
    if (type === MarkParameterType.Number) {
      this.form.setControl('availableValues', new FormControl());
      return;
    }
    const formGroups: FormGroup[] = setFormGroups
      ? this.parameter.availableValues.map(() => this.createAvailableValueFormGroup())
      : [];
    this.form.setControl('availableValues', new FormArray(formGroups, Validators.required));
  }

  private createAvailableValueFormGroup(): FormGroup {
    return new FormGroup({
      key: new FormControl('', [this.getAvailableValueUniquenessValidator('key'), Validators.required]),
      value: new FormControl(0, [this.getAvailableValueUniquenessValidator('value'), Validators.required])
    });
  }

  private getAvailableValueUniquenessValidator(controlKey: string): ValidatorFn {
    return (control: AbstractControl) => {
      if (isNullOrUndefined(this.availableValuesFormArray?.controls)) {
        return null;
      }
      const value: string = control.value;
      const values: string[] = this.availableValuesFormArray.controls.map(
        (formGroup: FormGroup) => formGroup.get(controlKey).value
      );

      const sameValuesCount: number = values.filter((formArrayValue: string) => formArrayValue === value).length;

      if (sameValuesCount > 1) {
        return { notUnique: true };
      }
      return null;
    };
  }

  private getVariableNameValidator(): ValidatorFn {
    return (control: AbstractControl) => {
      const value: string = control.value;
      if (isNullOrUndefined(value) || value.length < 1) {
        return null;
      }
      const sameValuesCount: number = this.variableNames.filter((variableName: string) => variableName === value)
        .length;
      if (this.hasFakeId ? sameValuesCount > 0 : sameValuesCount > 1) {
        return { notUnique: true };
      }
      if (isNullOrUndefined(value[0].match(REGEXP_PATTERNS.onlyLatinChars))) {
        return { firstIsNumber: true };
      }
      if (isNullOrUndefined(value.match(new RegExp(REGEXP_PATTERNS.noSpecials, 'g')))) {
        return null;
      }
      return { special: true };
    };
  }

  private getRequiredStringValidator(): ValidatorFn {
    return (control: AbstractControl) => {
      const value: string = control.value;
      if (isNullOrUndefined(value) || value.trim() === '') {
        return { isEmpty: true };
      }
      return null;
    };
  }
}
