import { Component, Inject, OnDestroy, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { MAT_DIALOG_DATA, MatDialogRef } from '@angular/material/dialog';
import { Duration, StageModel } from '@app/declarations';
import { dateClearTime } from '@app/functions';
import { isNullOrUndefined } from '@app/functions/is-null-or-undefined.function';
import { dateRangeValidator } from '@app/functions/validators/date-range.validator';
import { trimmedStringLengthValidator } from '@app/functions/validators/trimmed-string-length.validator';
import { isNil } from 'lodash';
import { Observable, Subject } from 'rxjs';
import { distinctUntilChanged, map, takeUntil } from 'rxjs/operators';

export interface CreateStageDialogModel {
  duration: Duration;
  isSpecial: boolean;
  isAvalibleChangeOfType: boolean;
  stage?: Partial<StageModel>;
}

@Component({
  selector: 'app-create-stage',
  templateUrl: './create-stage.component.html',
  styleUrls: ['./create-stage.component.scss']
})
export class CreateStageComponent implements OnInit, OnDestroy {
  public get isEditing(): boolean {
    return !isNullOrUndefined(this.data.stage.id);
  }

  private readonly unsubscribe$: Subject<void> = new Subject<void>();

  public form: FormGroup;
  private static readonly defaultStage: Partial<StageModel> = {
    name: null,
    description: null,
    startDate: new Date(),
    endDate: new Date(),
    workingGroupCosts: null,
    travelExpenses: null,
    cost: null
  };

  constructor(
    @Inject(MAT_DIALOG_DATA) public readonly data: CreateStageDialogModel,
    private readonly formBuilder: FormBuilder,
    private readonly dialogRef: MatDialogRef<CreateStageComponent>
  ) {
    if (isNil(this.data.stage)) {
      this.data.stage = { ...CreateStageComponent.defaultStage };
    }
    this.data.duration = {
      start: dateClearTime(this.data.duration.start),
      end: dateClearTime(this.data.duration.end)
    };
  }

  public ngOnInit(): void {
    this.form = this.formBuilder.group(
      {
        name: [this.data.stage.name, [Validators.required, trimmedStringLengthValidator()]],

        description: [this.data.stage.description],

        startDate: [dateClearTime(this.data.stage.startDate), Validators.required],

        endDate: [dateClearTime(this.data.stage.endDate), Validators.required],

        isNotSpecial: [!this.data.isSpecial],

        cost: [this.data.stage.cost, [Validators.required, Validators.min(0)]],

        workingGroupCosts: [this.data.stage.workingGroupCosts, [Validators.min(0), Validators.required]],

        travelExpenses: [this.data.stage.travelExpenses, [Validators.min(0), Validators.required]]
      },
      {
        validator: dateRangeValidator('startDate', 'endDate', this.data.duration)
      }
    );

    if (this.data.isSpecial) {
      this.disableOptionalValues();
    }

    if (!this.data.isAvalibleChangeOfType) {
      this.form.get('isNotSpecial').disable();
      return;
    }

    const isNotSpecialChanges$: Observable<boolean> = this.form.valueChanges.pipe(
      takeUntil(this.unsubscribe$),
      map((formValue: { isNotSpecial: boolean }) => formValue.isNotSpecial),
      distinctUntilChanged()
    );

    isNotSpecialChanges$.subscribe((isNotSpecial: boolean) => {
      if (isNotSpecial) {
        this.enableOptionalValues();
        this.form.get('cost').setValue(this.data.stage.cost);
        this.form.get('workingGroupCosts').setValue(this.data.stage.workingGroupCosts);
        this.form.get('travelExpenses').setValue(this.data.stage.travelExpenses);
        return;
      }

      this.disableOptionalValues();
    });
  }

  public ngOnDestroy(): void {
    this.unsubscribe$.next();
    this.unsubscribe$.complete();
  }

  public closeWithoutSaving(): void {
    this.dialogRef.close(null);
  }

  public closeWithData(): void {
    this.dialogRef.close({
      ...this.data.stage,
      ...this.form.value,
      isSpecial: this.data.isAvalibleChangeOfType ? !this.form.value.isNotSpecial : this.data.isSpecial
    });
  }

  private disableOptionalValues(): void {
    this.form.get('cost').disable();
    this.form.get('cost').setValue(null);
    this.form.get('workingGroupCosts').disable();
    this.form.get('workingGroupCosts').setValue(null);
    this.form.get('travelExpenses').disable();
    this.form.get('travelExpenses').setValue(null);
  }

  private enableOptionalValues(): void {
    this.form.get('cost').enable();
    this.form.get('workingGroupCosts').enable();
    this.form.get('travelExpenses').enable();
  }
}
