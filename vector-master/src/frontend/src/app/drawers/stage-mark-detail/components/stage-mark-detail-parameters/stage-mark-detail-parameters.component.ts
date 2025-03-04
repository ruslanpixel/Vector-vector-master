import { ChangeDetectionStrategy, Component, Input, OnDestroy, OnInit } from '@angular/core';
import { FormControl, Validators } from '@angular/forms';
import {
  MarkParameterModel,
  ParameterValuesModel,
  PermissionName,
  PermissionType,
  StageMarkDetailModel,
  StageMarkDrawerData,
  StageMarkParameterValue,
  StageMarkStatus
} from '@app/declarations';
import { LaborPredictModel } from '@app/declarations/models/labor-predict-model';
import {
  filterFalsy,
  filterNotNil,
  getPermissionString,
  isNonEmptyArray,
  isNullOrUndefined,
  minValueValidator,
  tapError
} from '@app/functions';
import { AlertService, MarksRequestsService, StageMarksRequestsService } from '@app/services';
import { CurrentUserState, StageMarkDetailActions, StageMarkDetailState } from '@app/stores';
import { Store } from '@ngxs/store';
import { BehaviorSubject, Observable, ReplaySubject, Subscription } from 'rxjs';
import { map, switchMap, take, withLatestFrom } from 'rxjs/operators';

@Component({
  selector: 'app-stage-mark-detail-parameters',
  templateUrl: './stage-mark-detail-parameters.component.html',
  styleUrls: ['./stage-mark-detail-parameters.component.scss'],
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class StageMarkDetailParametersComponent implements OnInit, OnDestroy {
  @Input() public drawerData: StageMarkDrawerData;

  public readonly laborFormControl: FormControl = new FormControl(null, [Validators.required, minValueValidator(0)]);

  public readonly canEditStageMarkParameters$: Observable<boolean> = this.store.select(
    CurrentUserState.hasTargetPermission(
      getPermissionString(PermissionName.StageMarkParameterValues, PermissionType.Edit)
    )
  );

  public readonly stageMarkDetail$: Observable<StageMarkDetailModel> = this.store
    .select(StageMarkDetailState)
    .pipe(filterNotNil());
  public readonly stageMarkParametersValue$: ReplaySubject<StageMarkParameterValue[]> = new ReplaySubject(1);
  public readonly stageMarkParameters$: ReplaySubject<MarkParameterModel[]> = new ReplaySubject(1);
  private readonly changedStageMarkParameterValues$: BehaviorSubject<StageMarkParameterValue[]> = new BehaviorSubject(
    null
  );

  public readonly stageMarkStatus: typeof StageMarkStatus = StageMarkStatus;

  public readonly checkShortErrorValues$: BehaviorSubject<string[]> = new BehaviorSubject([]);

  public readonly isEmpty$: BehaviorSubject<boolean> = new BehaviorSubject<boolean>(true);

  private readonly subscription: Subscription = new Subscription();

  constructor(
    private readonly store: Store,
    private readonly marksRequestsService: MarksRequestsService,
    private readonly stageMarksRequestsService: StageMarksRequestsService,
    private readonly alertService: AlertService
  ) {
    this.subscription.add(this.setLaborFormValue()).add(this.disableLaborFormIfCannotEdit());
  }

  public ngOnInit(): void {
    if (!isNullOrUndefined(this.drawerData)) {
      this.getParameters();
      this.getParameterValues();
    }
  }

  public ngOnDestroy(): void {
    this.subscription.unsubscribe();
  }

  public saveParameters(): void {
    this.changedStageMarkParameterValues$
      .pipe(
        filterNotNil(),
        map((stageMarkParametersValues: StageMarkParameterValue[]) => {
          const parameterValues: ParameterValuesModel = { values: stageMarkParametersValues };
          return parameterValues;
        }),
        switchMap((parameterValuesForBackend: ParameterValuesModel) =>
          this.stageMarksRequestsService.putParameterValues(this.drawerData.stageMarkId, parameterValuesForBackend)
        ),
        tapError(() => {
          this.alertService.error('Не удалось сохранить параметры');
        })
      )
      .subscribe(() => this.alertService.success('Параметры сохранены'));
  }

  public updateChangedMarkValues(stageMarkParameterValues: StageMarkParameterValue[]): void {
    this.changedStageMarkParameterValues$.next(stageMarkParameterValues);
  }

  public getPrediction(): void {
    this.checkShortErrorValues$.next([]);

    this.stageMarkDetail$
      .pipe(
        take(1),
        withLatestFrom(this.changedStageMarkParameterValues$),
        switchMap(([stageMarkDetail, stageMarkParameterValues]: [StageMarkDetailModel, StageMarkParameterValue[]]) => {
          return this.stageMarksRequestsService.predict(
            stageMarkDetail.markId,
            stageMarkParameterValues,
            this.drawerData.stageMarkId
          );
        })
      )
      .subscribe((laborPredict: LaborPredictModel) => {
        if (!isNonEmptyArray(laborPredict.errorTypes)) {
          this.laborFormControl.setValue(laborPredict.predictedLabor);
        }
        this.checkShortErrorValues$.next(laborPredict.errorTypes);
      });
  }

  public setLabor(): void {
    const labor: number = this.laborFormControl.value;
    this.stageMarksRequestsService
      .putLabor(this.drawerData.stageMarkId, labor)
      .pipe(tapError(() => this.alertService.error('Не удалось установить трудозатраты')))
      .subscribe(() => {
        this.store.dispatch(new StageMarkDetailActions.UpdateLabor(labor));
        this.alertService.success('Трудозатраты установлены');
      });
  }

  private setLaborFormValue(): Subscription {
    return this.stageMarkDetail$.subscribe((stageMarkDetail: StageMarkDetailModel) => {
      this.laborFormControl.setValue(stageMarkDetail.labor);
    });
  }

  private disableLaborFormIfCannotEdit(): Subscription {
    return this.canEditStageMarkParameters$.pipe(filterFalsy()).subscribe(() => {
      this.laborFormControl.disable();
    });
  }

  private getParameters(): void {
    this.stageMarkDetail$
      .pipe(
        take(1),
        switchMap((stageMarkDetail: StageMarkDetailModel) =>
          this.marksRequestsService.getParameters(stageMarkDetail.markId)
        )
      )
      .subscribe((stageMarkParameters: MarkParameterModel[]) => {
        this.stageMarkParameters$.next(stageMarkParameters);
        if (isNonEmptyArray(stageMarkParameters)) {
          this.isEmpty$.next(false);
        }
      });
  }

  private getParameterValues(): void {
    this.stageMarksRequestsService
      .getParameterValues(this.drawerData.stageMarkId)
      .subscribe((stageMarkParametersValue: ParameterValuesModel) =>
        this.stageMarkParametersValue$.next(stageMarkParametersValue.values)
      );
  }
}
