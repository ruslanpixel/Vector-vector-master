import { ChangeDetectionStrategy, Component, EventEmitter, OnDestroy, Output } from '@angular/core';
import { FormControl, FormGroup, Validators } from '@angular/forms';
import {
  DocumentInfoModel,
  Duration,
  MarkParameterModel,
  PermissionName,
  PermissionType,
  ProjectModel,
  StageMarkParameterValue,
  StageModel,
  StagesTreeAddMarksAction,
  StringDuration
} from '@app/declarations';
import { CreateMarkOnStageModel } from '@app/declarations/models/create-mark-on-stage.model';
import { LaborPredictModel } from '@app/declarations/models/labor-predict-model';
import { MasterStageMarkCurrentMarkModel } from '@app/declarations/models/master-stage-mark-current-mark.model';
import { MasterStageMarkModel } from '@app/declarations/models/master-stage-mark.model';
import {
  convertDateForBackend,
  dateClearTime,
  filterNotNil,
  getPermissionString,
  isNonEmptyArray,
  isNullOrUndefined
} from '@app/functions';
import { minValueValidator } from '@app/functions/validators';
import { durationValidator } from '@app/functions/validators/duration.valudator';
import { AddingStageMarksManyService } from '@app/services';
import { ProjectsRequestsService, StageMarksRequestsService, StagesRequestsService } from '@app/services/requests';
import { CurrentMasterStageMarkActions, CurrentUserState, MarksTreeActions } from '@app/stores';
import { Store } from '@ngxs/store';
import { isBefore } from 'date-fns';
import { BehaviorSubject, forkJoin, Observable, of, Subscription } from 'rxjs';
import { distinctUntilKeyChanged, filter, first, map, switchMap, take, withLatestFrom } from 'rxjs/operators';

import { StageMarkCreationWizardService } from '../../services';

@Component({
  selector: 'app-editing-stage-marks-step',
  templateUrl: './editing-stage-marks-step.component.html',
  styleUrls: ['./editing-stage-marks-step.component.scss'],
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class EditingStageMarksStepComponent implements OnDestroy {
  @Output() public closeDrawer: EventEmitter<void> = new EventEmitter<void>();

  public readonly isStageMarkParametersFormInvalid$: BehaviorSubject<boolean> = new BehaviorSubject(false);

  public readonly defaultEditorValue: string = '{"ops":[{"insert":"\\n"}]}';

  private readonly dateToday: Date = dateClearTime(new Date());

  private readonly masterStageMark$: Observable<MasterStageMarkModel> = this.stageMarkCreationWizardService
    .masterStageMark$;

  public readonly currentMasterStageMark$: Observable<MasterStageMarkCurrentMarkModel> = this
    .stageMarkCreationWizardService.currentMasterStageMark$;

  public readonly currentMasterMarkGroup: FormGroup = new FormGroup({
    dateRange: new FormControl(null),
    description: new FormControl(),
    labor: new FormControl(null, [Validators.required, minValueValidator(0)])
  });

  public readonly stageMarkList$: Observable<MasterStageMarkCurrentMarkModel[]> = this.masterStageMark$.pipe(
    map((masterStageMark: MasterStageMarkModel) => masterStageMark.marks)
  );

  public readonly durationLimitation$: Observable<
    Duration
  > = this.stageMarkCreationWizardService.durationLimitation$.pipe(
    map((durationLimitation: Duration) => {
      if (isBefore(durationLimitation.start, this.dateToday)) {
        const modifiedLimitation: Duration = { start: this.dateToday, end: durationLimitation.end };
        this.currentMasterMarkGroup.get('dateRange').setValidators(durationValidator(modifiedLimitation));
        return modifiedLimitation;
      }
      this.currentMasterMarkGroup.get('dateRange').setValidators(durationValidator(durationLimitation));
      return durationLimitation;
    })
  );

  public readonly currentProject$: Observable<ProjectModel> = this.masterStageMark$.pipe(
    filter((masterStageMark: MasterStageMarkModel) => !isNullOrUndefined(masterStageMark.projectId)),
    distinctUntilKeyChanged('projectId'),
    switchMap((masterStageMark: MasterStageMarkModel) => this.projectsRequestsService.get(masterStageMark.projectId))
  );

  public readonly currentStage$: Observable<StageModel> = this.masterStageMark$.pipe(
    filter((masterStageMark: MasterStageMarkModel) => !isNullOrUndefined(masterStageMark.stageId)),
    distinctUntilKeyChanged('stageId'),
    switchMap((masterStageMark: MasterStageMarkModel) => this.stagesRequestsService.get(masterStageMark.stageId))
  );

  public readonly isDurationInvalid$: Observable<boolean> = this.masterStageMark$.pipe(
    filter((masterStageMark: MasterStageMarkModel) => isNonEmptyArray(masterStageMark.marks)),
    map((masterStageMark: MasterStageMarkModel) =>
      masterStageMark.marks.some(
        (mark: MasterStageMarkCurrentMarkModel) =>
          isBefore(mark.dateRange.start, this.dateToday) || isBefore(mark.dateRange.end, this.dateToday)
      )
    )
  );

  public readonly isMarkPropertiesUnfilled$: Observable<boolean> = this.masterStageMark$.pipe(
    filter((masterStageMark: MasterStageMarkModel) => isNonEmptyArray(masterStageMark.marks)),
    map((masterStageMark: MasterStageMarkModel) =>
      masterStageMark.marks.some(
        (mark: MasterStageMarkCurrentMarkModel) =>
          (!isNonEmptyArray(mark.parameterValues) && isNonEmptyArray(mark.parameters)) ||
          mark.parameterValues.some((parameterValue: StageMarkParameterValue) =>
            mark.parameters.some((parameter: MarkParameterModel) => {
              if (parameter.id === parameterValue.markParameterId) {
                return isNullOrUndefined(parameterValue.value) && parameter.isEnabled;
              }
            })
          )
      )
    )
  );

  public readonly canEditStageMarkParameters$: Observable<boolean> = this.store.select(
    CurrentUserState.hasTargetPermission(
      getPermissionString(PermissionName.StageMarkParameterValues, PermissionType.Edit)
    )
  );

  public readonly checkShortErrorValues$: BehaviorSubject<string[]> = new BehaviorSubject([]);

  private readonly subscription: Subscription = new Subscription();

  constructor(
    private readonly addingStageMarksManyService: AddingStageMarksManyService,
    private readonly stageMarkCreationWizardService: StageMarkCreationWizardService,
    private readonly stagesRequestsService: StagesRequestsService,
    private readonly projectsRequestsService: ProjectsRequestsService,
    private readonly stageMarksRequestsService: StageMarksRequestsService,
    private readonly store: Store
  ) {
    this.handleCurrentMasterStageMark();
    this.handleCurrentMasterStageMarkGroup();
  }

  public ngOnDestroy(): void {
    this.subscription.unsubscribe();
    this.store.dispatch(new CurrentMasterStageMarkActions.Reset());
  }

  public isStageMarkSelected(stageMark: MasterStageMarkCurrentMarkModel): Observable<boolean> {
    return this.currentMasterStageMark$.pipe(
      map(
        (currentMasterStageMark: MasterStageMarkCurrentMarkModel) => currentMasterStageMark?.markId === stageMark.markId
      )
    );
  }

  public setCurrentMark(stageMark: MasterStageMarkCurrentMarkModel): void {
    this.checkShortErrorValues$.next([]);
    this.store.dispatch(new CurrentMasterStageMarkActions.SetInitialState(stageMark));
  }

  public uploadFiles(document: DocumentInfoModel): void {
    this.store.dispatch(new CurrentMasterStageMarkActions.AddDocument(document));
  }

  public removeFileFromList(documentId: string): void {
    this.store.dispatch(new CurrentMasterStageMarkActions.RemoveDocumentById(documentId));
  }

  public saveStageMark(): void {
    this.masterStageMark$
      .pipe(
        first(),
        filter((masterStageMark: MasterStageMarkModel) => isNonEmptyArray(masterStageMark.marks)),
        map((masterStageMark: MasterStageMarkModel) => {
          const marksOnStage: CreateMarkOnStageModel[] = masterStageMark.marks.map(
            EditingStageMarksStepComponent.convertMarkForBackend
          );
          return marksOnStage;
        }),
        withLatestFrom(this.masterStageMark$),
        switchMap(([marksOnStage, masterStageMark]: [CreateMarkOnStageModel[], MasterStageMarkModel]) => {
          const addMarksAction: StagesTreeAddMarksAction = {
            parentId: masterStageMark.stageId,
            marksCount: marksOnStage.length,
            isNotLoading: true
          };

          this.store.dispatch(new CurrentMasterStageMarkActions.Reset());
          return forkJoin(
            this.stagesRequestsService.postMarks(masterStageMark.stageId, marksOnStage),
            of(addMarksAction)
          );
        })
      )
      .subscribe(([marksOnStage, addMarksAction]: [CreateMarkOnStageModel[], StagesTreeAddMarksAction]) => {
        this.addingStageMarksManyService.addedMarks$.next(addMarksAction);
        marksOnStage.forEach((markOnStage: CreateMarkOnStageModel) => {
          this.store.dispatch(new MarksTreeActions.UpdateStageMarkCountById(markOnStage.markId));
        });
      });

    this.closeDrawer.emit();
  }

  public updateCurrentStageMarkParameterValues(stageMarkParameterValues: StageMarkParameterValue[]): void {
    this.store.dispatch(new CurrentMasterStageMarkActions.Update({ parameterValues: stageMarkParameterValues }));
  }

  public handleParametersFormInvalidity(invalid: boolean): void {
    this.isStageMarkParametersFormInvalid$.next(invalid);
  }

  public getPrediction(): void {
    this.checkShortErrorValues$.next([]);

    this.currentMasterStageMark$
      .pipe(
        take(1),
        switchMap((currentStageMark: MasterStageMarkCurrentMarkModel) => {
          return this.stageMarksRequestsService.predict(currentStageMark.markId, currentStageMark.parameterValues);
        })
      )
      .subscribe((laborPredict: LaborPredictModel) => {
        if (!isNonEmptyArray(laborPredict.errorTypes)) {
          this.currentMasterMarkGroup.get('labor').setValue(laborPredict.predictedLabor);
        }
        this.checkShortErrorValues$.next(laborPredict.errorTypes);
      });
  }

  private handleCurrentMasterStageMark(): void {
    this.subscription.add(
      this.currentMasterStageMark$
        .pipe(filterNotNil(), distinctUntilKeyChanged('markId'))
        .subscribe((stageMark: MasterStageMarkCurrentMarkModel) => {
          if (
            isBefore(stageMark.dateRange.start, this.dateToday) &&
            !isBefore(stageMark.dateRange.end, this.dateToday)
          ) {
            this.currentMasterMarkGroup
              .get('dateRange')
              .setValue({ start: this.dateToday, end: stageMark.dateRange.end });
          } else {
            this.currentMasterMarkGroup.get('dateRange').setValue(stageMark.dateRange);
          }
          this.currentMasterMarkGroup
            .get('description')
            .setValue(stageMark.description?.trim() === '' ? this.defaultEditorValue : stageMark.description);
          this.currentMasterMarkGroup.get('labor').setValue(stageMark.labor === 0 ? 0 : stageMark.labor);
        })
    );
  }

  private handleCurrentMasterStageMarkGroup(): void {
    this.subscription.add(
      this.currentMasterMarkGroup.valueChanges.subscribe((value: Partial<MasterStageMarkCurrentMarkModel>) => {
        this.store.dispatch(new CurrentMasterStageMarkActions.Update(value));
      })
    );
  }

  private static convertMarkForBackend(stageMark: MasterStageMarkCurrentMarkModel): CreateMarkOnStageModel {
    const documentIds: string[] = stageMark.documents.map((document: DocumentInfoModel) => document.id);
    const convertedStartDateRange: string = convertDateForBackend(stageMark.dateRange.start);
    const convertedEndDateRange: string = convertDateForBackend(stageMark.dateRange.end);
    const convertedDateRange: StringDuration = { start: convertedStartDateRange, end: convertedEndDateRange };

    const convertedMark: CreateMarkOnStageModel = {
      markId: stageMark.markId,
      description: stageMark.description,
      dateRange: convertedDateRange,
      documentIds,
      labor: stageMark.labor,
      values: stageMark.parameterValues
    };

    return convertedMark;
  }
}
