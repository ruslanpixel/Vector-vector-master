import { AsyncPipe } from '@angular/common';
import { ChangeDetectionStrategy, Component, EventEmitter, Input, OnInit, Output } from '@angular/core';
import { FormControl, FormGroup, Validators } from '@angular/forms';
import { MatDialog } from '@angular/material/dialog';
import { DocumentInfoModel, Duration, PermissionName, PermissionType, StageMarkStatus } from '@app/declarations';
import { StageMarkDrawerData } from '@app/declarations/interfaces/stage-mark-drawer-data.interface';
import { StageMarkDetailModel } from '@app/declarations/models/stage-mark-detail.model';
import { AssignTeamsToStageComponent, AssignTeamsToStageDialogData } from '@app/dialogs';
import { getPermissionString } from '@app/functions';
import { filterNotNil } from '@app/functions/rxjs-operators';
import { durationValidator } from '@app/functions/validators/duration.valudator';
import { CurrentUserState, StageMarkDetailActions, StageMarkDetailState } from '@app/stores';
import { Store } from '@ngxs/store';
import { BehaviorSubject, combineLatest, Observable } from 'rxjs';
import { map, shareReplay, take } from 'rxjs/operators';

interface StageMarkDetailFormModel {
  stageMarkDescription: string;
  stageMarkDateRange: Duration;
}
enum EditingMode {
  Enabled,
  Disabled
}

@Component({
  selector: 'app-stage-mark-detail-info',
  templateUrl: './stage-mark-detail-info.component.html',
  styleUrls: ['./stage-mark-detail-info.component.scss'],
  changeDetection: ChangeDetectionStrategy.OnPush,
  providers: [AsyncPipe]
})
export class StageMarkDetailInfoComponent implements OnInit {
  @Input() public drawerData: StageMarkDrawerData;
  @Output() public closeDrawer: EventEmitter<void> = new EventEmitter();

  private readonly defaultEditorValue: string = '{"ops":[{"insert":"\\n"}]}';

  public readonly editingMode$: BehaviorSubject<EditingMode> = new BehaviorSubject<EditingMode>(EditingMode.Disabled);
  public readonly EditingMode: typeof EditingMode = EditingMode;
  public readonly canEdit$: BehaviorSubject<boolean> = new BehaviorSubject(false);
  public readonly form: FormGroup = new FormGroup({
    stageMarkDescription: new FormControl(this.defaultEditorValue),
    stageMarkDateRange: new FormControl()
  });

  public readonly stageMarkDetail$: Observable<StageMarkDetailModel> = this.store
    .select(StageMarkDetailState)
    .pipe(filterNotNil(), shareReplay(1));

  public readonly canChangeStatus$: Observable<boolean> = combineLatest([
    this.stageMarkDetail$,
    this.store.select(
      CurrentUserState.hasTargetPermission(
        getPermissionString(PermissionName.StageMarkStatus, PermissionType.TeamLeaderFlow)
      )
    )
  ]).pipe(
    map(
      ([stageMarkDetail, canChangeStatus]: [StageMarkDetailModel, boolean]) =>
        canChangeStatus && stageMarkDetail.status !== StageMarkStatus.Done
    )
  );

  public readonly canChangeStatusFromDone$: Observable<boolean> = this.store.select(
    CurrentUserState.hasTargetPermission(
      getPermissionString(PermissionName.StageMarkStatus, PermissionType.ProjectManagerFlow)
    )
  );

  constructor(private readonly matDialog: MatDialog, private readonly store: Store) {}

  public ngOnInit(): void {
    this.setFormValues();
    this.checkStageMarkEditPermission();
  }

  public close(): void {
    this.editingMode$.next(EditingMode.Disabled);
    this.closeDrawer.emit();
  }
  public edit(): void {
    this.editingMode$.next(EditingMode.Enabled);
  }
  public save(): void {
    this.saveFormValues();
    this.store.dispatch(new StageMarkDetailActions.SaveAndClearState());
    this.close();
  }

  public cancel(): void {
    this.setFormValues();
    this.store.dispatch(new StageMarkDetailActions.GetById(this.drawerData.stageMarkId));
    this.editingMode$.next(EditingMode.Disabled);
  }

  public changeTeams(teamIds: string[]): void {
    this.matDialog
      .open<AssignTeamsToStageComponent, AssignTeamsToStageDialogData, string[]>(AssignTeamsToStageComponent, {
        data: { selectedTeamIds: teamIds, selectedTeamsMode: true }
      })
      .afterClosed()
      .pipe(filterNotNil(), take(1))
      .subscribe((newTeamIds: string[]) => {
        this.store.dispatch(new StageMarkDetailActions.UpdateTeams(newTeamIds));
      });
  }

  public uploadFiles(document: DocumentInfoModel): void {
    this.store.dispatch(new StageMarkDetailActions.AddDocument(document));
  }

  public removeFileFromList(documentId: string): void {
    this.store.dispatch(new StageMarkDetailActions.RemoveDocumentById(documentId));
  }
  private setFormValues(): void {
    this.stageMarkDetail$.pipe(filterNotNil(), take(1)).subscribe((stageMark: StageMarkDetailModel) => {
      const formModel: StageMarkDetailFormModel = {
        stageMarkDescription: stageMark.description,
        stageMarkDateRange: stageMark.dateRange
      };

      this.form.setValue(formModel);
      this.form
        .get('stageMarkDateRange')
        .setValidators([
          durationValidator(stageMark.parentDuration, stageMark.largestChildrenDuration),
          Validators.required
        ]);
    });
  }
  private checkStageMarkEditPermission(): void {
    this.store
      .select(CurrentUserState.hasTargetPermission(getPermissionString(PermissionName.StageMarks, PermissionType.Edit)))
      .pipe(take(1))
      .subscribe((canEditStageMark: boolean) => {
        this.canEdit$.next(this.drawerData.canEdit && canEditStageMark);
      });
  }
  private saveFormValues(): void {
    const formValue: StageMarkDetailFormModel = this.form.value;
    this.store.dispatch(
      new StageMarkDetailActions.UpdateDescriptionDateRange(
        formValue.stageMarkDescription,
        formValue.stageMarkDateRange
      )
    );
  }
}
