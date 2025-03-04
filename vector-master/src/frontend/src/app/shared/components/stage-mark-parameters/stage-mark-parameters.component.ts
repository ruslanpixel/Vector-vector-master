import {
  ChangeDetectionStrategy,
  Component,
  EventEmitter,
  Input,
  OnChanges,
  OnDestroy,
  Output,
  SimpleChanges,
  ViewEncapsulation
} from '@angular/core';
import { FormControl, FormGroup, Validators } from '@angular/forms';
import { MarkParameterModel, MarkParameterType, StageMarkParameterValue } from '@app/declarations';
import { MarkParameterKeyValuePair } from '@app/declarations/models/mark-parameter-key-value-pair.model';
import { isNonEmptyArray, isNull, isNullOrUndefined } from '@app/functions';
import { isEmptyString } from '@app/functions/';
import { DropdownItem } from '@meistersoft/pupakit';
import { Subscription } from 'rxjs';
import { startWith } from 'rxjs/operators';

@Component({
  selector: 'app-stage-mark-parameters',
  templateUrl: './stage-mark-parameters.component.html',
  styleUrls: ['./stage-mark-parameters.component.scss'],
  encapsulation: ViewEncapsulation.Emulated,
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class StageMarkParametersComponent implements OnChanges, OnDestroy {
  @Input() public markParameters: MarkParameterModel[];
  @Input() public markParameterValues: StageMarkParameterValue[];
  @Input() public isStageMarkInStatusDone: boolean = false;
  @Input() public canEditStageMarkParameters: boolean = false;

  @Output() public markParameterValuesChange: EventEmitter<StageMarkParameterValue[]> = new EventEmitter();
  @Output() public formInvalidityChange: EventEmitter<boolean> = new EventEmitter();

  public stageMarkParametersGroup: FormGroup = new FormGroup({});
  public readonly optionsMap: Map<string, DropdownItem<number>[]> = new Map();

  private stageMarkParametersGroupValueChangesSubscription: Subscription;

  public ngOnChanges(changes: SimpleChanges): void {
    const markParameters: MarkParameterModel[] = isNullOrUndefined(changes.markParameters)
      ? undefined
      : changes.markParameters.currentValue;
    const markParameterValues: StageMarkParameterValue[] = isNullOrUndefined(changes.markParameterValues)
      ? undefined
      : changes.markParameterValues.currentValue;

    if (isNullOrUndefined(markParameters) && !isNonEmptyArray(markParameters)) {
      return;
    }

    this.stageMarkParametersGroup = new FormGroup({});
    for (const markParameter of markParameters) {
      if (markParameter.isEnabled) {
        this.stageMarkParametersGroup.addControl(markParameter.id, new FormControl(null, Validators.required));
      } else {
        this.stageMarkParametersGroup.addControl(markParameter.id, new FormControl({ value: null, disabled: true }));
      }

      if (markParameter.type === MarkParameterType.Dictionary) {
        const availableOptions: DropdownItem<number>[] = this.getDropdownItems(markParameter.availableValues);
        this.optionsMap.set(markParameter.id, availableOptions);
      }
      if (isNullOrUndefined(markParameterValues) && !isNonEmptyArray(markParameterValues)) {
        continue;
      }
      for (const markParameterValue of markParameterValues) {
        if (markParameterValue.markParameterId === markParameter.id) {
          this.stageMarkParametersGroup.get(markParameterValue.markParameterId).setValue(markParameterValue.value);
          if (this.isStageMarkInStatusDone && !isNullOrUndefined(markParameterValue.value)) {
            this.stageMarkParametersGroup.get(markParameterValue.markParameterId).disable();
          }
        }
      }
    }

    if (!this.canEditStageMarkParameters) {
      this.stageMarkParametersGroup.disable();
    }

    this.formGroupSubscriptionUnsubscribe();
    this.stageMarkParametersGroupValueChangesSubscription = this.handleStageMarkParametersGroup();
  }

  public ngOnDestroy(): void {
    this.formGroupSubscriptionUnsubscribe();
  }

  private handleStageMarkParametersGroup(): Subscription {
    return this.stageMarkParametersGroup.valueChanges.pipe(startWith(undefined)).subscribe(() => {
      const values: any = this.stageMarkParametersGroup.getRawValue();
      const isFormInvalid: boolean = this.stageMarkParametersGroup.invalid;
      const markParameterValues: StageMarkParameterValue[] = Object.keys(values).map((key: string) => ({
        markParameterId: key,
        value: isEmptyString(values[key]) || isNull(values[key]) ? null : Number(values[key])
      }));
      this.markParameterValuesChange.emit(markParameterValues);
      this.formInvalidityChange.emit(isFormInvalid);
    });
  }

  private formGroupSubscriptionUnsubscribe(): void {
    if (!isNullOrUndefined(this.stageMarkParametersGroupValueChangesSubscription)) {
      this.stageMarkParametersGroupValueChangesSubscription.unsubscribe();
    }
  }

  private getDropdownItems(availableValues: MarkParameterKeyValuePair[]): DropdownItem<number>[] {
    return availableValues.map((availableValue: MarkParameterKeyValuePair) => ({
      caption: availableValue.key,
      data: availableValue.value
    }));
  }
}
