import { StepperSelectionEvent } from '@angular/cdk/stepper';
import { ChangeDetectionStrategy, Component, Inject, OnDestroy, ViewChild } from '@angular/core';
import { FolderTreeModel, MasterStageMarkCurrentMarkModel, MasterStageMarkModel } from '@app/declarations';
import { DrawerRef } from '@app/declarations/classes/common';
import { isNonEmptyArray, isNullOrUndefined, notNil } from '@app/functions';
import { CurrentMasterStageMarkActions, MarksTreeActions, MarksTreeState, MasterStageMarkActions } from '@app/stores';
import { Store } from '@ngxs/store';
import { forkJoin, Observable, of } from 'rxjs';
import { filter, first, map, take } from 'rxjs/operators';

import { MarksSelectionStepComponent, ProjectSelectionStepComponent, StageSelectionStepComponent } from './components';
import { StageMarkCreationWizardService } from './services';

enum WizardSteps {
  SelectProject,
  SelectStage,
  SelectMark,
  EditMarks
}

@Component({
  selector: 'app-stage-mark-creation-wizard',
  templateUrl: './stage-mark-creation-wizard.component.html',
  styleUrls: ['./stage-mark-creation-wizard.component.scss'],
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class StageMarkCreationWizardComponent implements OnDestroy {
  @ViewChild(ProjectSelectionStepComponent) public readonly projectSelectionStep: ProjectSelectionStepComponent;
  @ViewChild(StageSelectionStepComponent) public readonly stageSelectionStep: StageSelectionStepComponent;
  @ViewChild(MarksSelectionStepComponent) public readonly marksSelectionStep: MarksSelectionStepComponent;

  public readonly masterStageMark$: Observable<MasterStageMarkModel> = this.stageMarkCreationWizardService
    .masterStageMark$;

  public currentStep: number = 0;

  private readonly marksTree$: Observable<FolderTreeModel[]> = this.store.select(MarksTreeState);

  public readonly isLoading$: Observable<boolean> = this.marksTree$.pipe(
    map((marksTree: FolderTreeModel[]) => !isNonEmptyArray(marksTree))
  );

  public readonly stageMarkList$: Observable<MasterStageMarkCurrentMarkModel[]> = this.masterStageMark$.pipe(
    map((masterStageMark: MasterStageMarkModel) => masterStageMark.marks)
  );

  public readonly currentMasterStageMark$: Observable<MasterStageMarkCurrentMarkModel> = this
    .stageMarkCreationWizardService.currentMasterStageMark$;

  constructor(
    @Inject(DrawerRef) private readonly drawerRef: DrawerRef,
    private readonly stageMarkCreationWizardService: StageMarkCreationWizardService,
    private readonly store: Store
  ) {
    this.masterStageMark$.pipe(notNil(), first()).subscribe((masterStageMark: MasterStageMarkModel) => {
      if (!isNullOrUndefined(masterStageMark.projectId)) {
        this.currentStep = WizardSteps.SelectStage;
      }
      if (!isNullOrUndefined(masterStageMark.stageId)) {
        this.currentStep = WizardSteps.SelectMark;
      }
    });

    this.getMarksTreeIfEmpty();
  }

  public ngOnDestroy(): void {
    this.store.dispatch(new MasterStageMarkActions.Clear());
  }

  public close(): void {
    this.drawerRef.close();
  }

  public get projectSelectionValid(): boolean {
    return isNullOrUndefined(this.projectSelectionStep)
      ? false
      : this.projectSelectionStep.selectedProjectControl.valid;
  }

  public get stageSelectionValid(): boolean {
    return isNullOrUndefined(this.stageSelectionStep) ? false : this.stageSelectionStep.selectedStageControl.valid;
  }

  public get marksSelectionValid$(): Observable<boolean> {
    return isNullOrUndefined(this.marksSelectionStep)
      ? of(false)
      : this.marksSelectionStep.selectedMarksIds$.pipe(
          map((selectedMarksIds: Set<string>) => selectedMarksIds.size > 0)
        );
  }

  public selectionChangeHandler(event: StepperSelectionEvent): void {
    if (event.selectedIndex !== WizardSteps.EditMarks) {
      return;
    }
    this.selectFirstStageMark();
  }

  private selectFirstStageMark(): void {
    forkJoin([this.currentMasterStageMark$.pipe(take(1)), this.stageMarkList$.pipe(take(1))]).subscribe(
      ([selectedStageMark, stageMarkList]: [MasterStageMarkCurrentMarkModel, MasterStageMarkCurrentMarkModel[]]) => {
        if (!isNullOrUndefined(selectedStageMark)) {
          return;
        }
        this.store.dispatch(new CurrentMasterStageMarkActions.SetInitialState(stageMarkList[0]));
      }
    );
  }

  private getMarksTreeIfEmpty(): void {
    this.marksTree$
      .pipe(
        take(1),
        filter((marksTree: FolderTreeModel[]) => !Array.isArray(marksTree))
      )
      .subscribe(() => this.store.dispatch(new MarksTreeActions.Get()));
  }
}
