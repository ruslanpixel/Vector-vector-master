import {
  ChangeDetectionStrategy,
  ChangeDetectorRef,
  Component,
  TrackByFunction,
  ViewEncapsulation
} from '@angular/core';
import { AbstractControl, FormControl, ValidatorFn } from '@angular/forms';
import { REGEXP_PATTERNS } from '@app/constants';
import {
  LaborPredictionCheckModel,
  LaborPredictionErrorText,
  MarkDetailModel,
  MarkFormulaDataModel,
  MarkParameterModel,
  PermissionName,
  PermissionType
} from '@app/declarations';
import { LaborPredictionCheckErrorsFactory } from '@app/declarations/classes/common';
import { createFakeId, filterNotNil, getPermissionString, isNullOrUndefined } from '@app/functions';
import { AlertService, MarksRequestsService } from '@app/services';
import {
  CurrentMarkParametersActions,
  CurrentMarkParametersState,
  CurrentMarkState,
  CurrentUserState
} from '@app/stores';
import { TranslateService } from '@ngx-translate/core';
import { Store } from '@ngxs/store';
import { combineLatest, Observable, ReplaySubject, Subscription } from 'rxjs';
import { distinctUntilChanged, filter, map, switchMap, take } from 'rxjs/operators';

@Component({
  selector: 'app-mark-parameters',
  templateUrl: './mark-parameters.component.html',
  styleUrls: ['./mark-parameters.component.scss'],
  encapsulation: ViewEncapsulation.Emulated,
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class MarkParametersComponent {
  public readonly formulaIsEnabledControl: FormControl = new FormControl(false);
  public readonly formulaControl: FormControl = new FormControl('', this.getFormulaValidator());

  public formulaValue: MarkFormulaDataModel = {
    formula: null,
    isEnabled: false
  };

  public get isFormulaEmpty(): boolean {
    return (
      (isNullOrUndefined(this.formulaValue.formula) || this.formulaValue.formula === '') && this.formulaControl.disabled
    );
  }

  public readonly markParameters$: Observable<MarkParameterModel[]> = this.store.select(CurrentMarkParametersState);
  public readonly markParameterVariableNames$: Observable<string[]> = this.markParameters$.pipe(
    map((parameters: MarkParameterModel[]) => parameters.map((parameter: MarkParameterModel) => parameter.variableName))
  );
  private readonly expandedParameterIds: Set<string> = new Set();

  private readonly currentMark$: Observable<MarkDetailModel> = this.store.select(CurrentMarkState).pipe(filterNotNil());

  public readonly isEditable$: Observable<boolean> = combineLatest([
    this.currentMark$,
    this.store.select(
      CurrentUserState.hasTargetPermission(getPermissionString(PermissionName.MarkParameters, PermissionType.Edit))
    )
  ]).pipe(
    filterNotNil(),
    map(
      ([currentMark, hasMarkParametersEditPermission]: [MarkDetailModel, boolean]) =>
        !currentMark.isPartMark && hasMarkParametersEditPermission
    )
  );

  private readonly subscription: Subscription = new Subscription();

  public readonly checkResult$: ReplaySubject<LaborPredictionCheckModel> = new ReplaySubject(1);
  public readonly checkErrors$: Observable<LaborPredictionErrorText[]> = this.checkResult$.pipe(
    filter((checkResult: LaborPredictionCheckModel) => !checkResult.success),
    switchMap((checkResult: LaborPredictionCheckModel) => {
      const errorsFactory: LaborPredictionCheckErrorsFactory = new LaborPredictionCheckErrorsFactory(
        this.translateService,
        checkResult.errors
      );
      return errorsFactory.getErrorTextDetailList();
    })
  );

  constructor(
    private readonly store: Store,
    private readonly marksRequestsService: MarksRequestsService,
    private readonly alertService: AlertService,
    private readonly changeDetectorRef: ChangeDetectorRef,
    private readonly translateService: TranslateService
  ) {
    this.subscription.add(this.handleCurrentMarkIdChanges()).add(this.handleFormulaIsEnabledChanges());
  }

  public readonly trackById: TrackByFunction<MarkParameterModel> = (_: number, parameter: MarkParameterModel) =>
    parameter.id;

  public addParameter(): void {
    const fakeId: string = createFakeId();
    this.toggleParameterExpansion(fakeId);
    this.store.dispatch(new CurrentMarkParametersActions.Add(fakeId));
  }

  public toggleParameterExpansion(parameterId: string): void {
    if (this.isParameterExpanded(parameterId)) {
      this.expandedParameterIds.delete(parameterId);
      return;
    }
    this.expandedParameterIds.add(parameterId);
  }

  public isParameterExpanded(parameterId: string): boolean {
    return this.expandedParameterIds.has(parameterId);
  }

  public saveFormula(): void {
    this.currentMark$
      .pipe(
        take(1),
        switchMap((mark: MarkDetailModel) => this.marksRequestsService.putFormula(mark.id, this.formulaControl.value))
      )
      .subscribe(
        () => this.alertService.success('Формула обновлена'),
        () => this.alertService.error('Не удалось обновить формулу')
      );
  }

  public checkLaborPrediction(): void {
    this.currentMark$
      .pipe(
        take(1),
        switchMap((currentMark: MarkDetailModel) => this.marksRequestsService.postCheck(currentMark.id))
      )
      .subscribe((checkResult: LaborPredictionCheckModel) => this.checkResult$.next(checkResult));
  }

  private handleFormulaIsEnabledChanges(): Subscription {
    return this.formulaIsEnabledControl.valueChanges
      .pipe(
        switchMap(() => this.currentMark$.pipe(take(1))),
        map((currentMark: MarkDetailModel) => currentMark.id),
        switchMap((markId: string) =>
          this.marksRequestsService.putFormulaEnabled(markId, this.formulaIsEnabledControl.value)
        ),
        map(() => this.formulaIsEnabledControl.value)
      )
      .subscribe((value: boolean) => this.setFormulaDisabledState(!value));
  }

  private handleCurrentMarkIdChanges(): Subscription {
    return this.currentMark$
      .pipe(
        map((mark: MarkDetailModel) => mark.id),
        distinctUntilChanged(),
        switchMap((markId: string) => this.marksRequestsService.getFormula(markId))
      )
      .subscribe((formulaData: MarkFormulaDataModel) => {
        this.formulaValue = formulaData;
        this.formulaIsEnabledControl.setValue(formulaData.isEnabled, { emitEvent: false });
        this.formulaControl.setValue(formulaData.formula, { emitEvent: false });
        this.setFormulaDisabledState(!formulaData.isEnabled);
        this.checkResult$.next(null);
        this.changeDetectorRef.markForCheck();
      });
  }

  private getFormulaValidator(): ValidatorFn {
    return (control: AbstractControl) => {
      const formula: string = control.value;

      if (isNullOrUndefined(formula?.match(REGEXP_PATTERNS.formulaInvalidChar))) {
        return null;
      }
      return { hasInvalidChars: true };
    };
  }

  private setFormulaDisabledState(isDisabled: boolean): void {
    if (isDisabled) {
      this.formulaControl.disable();
      return;
    }
    this.formulaControl.enable();
  }
}
