import { ChangeDetectionStrategy, Component, Input, ViewEncapsulation } from '@angular/core';
import {
  LaborPredictionErrorText,
  LaborPredictionErrorType,
  LaborPredictionStageMarkErrorTreeProjectModel,
  LaborPredictionWrongFormulaErrorType
} from '@app/declarations';
import { ModalsService } from '@app/features/modal/services/modals.service';
import { LaborPredictionStageMarkErrorTreeModalComponent } from '@app/modals';

@Component({
  selector: 'app-labor-prediction-check-errors',
  templateUrl: './labor-prediction-check-errors.component.html',
  styleUrls: ['./labor-prediction-check-errors.component.scss'],
  encapsulation: ViewEncapsulation.Emulated,
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class LaborPredictionCheckErrorsComponent {
  public readonly laborPredictionErrorType: typeof LaborPredictionErrorType = LaborPredictionErrorType;

  // tslint:disable-next-line: max-line-length
  public readonly laborPredictionWrongFormulaErrorType: typeof LaborPredictionWrongFormulaErrorType = LaborPredictionWrongFormulaErrorType;

  @Input() public errors: LaborPredictionErrorText[];

  constructor(private readonly modalsService: ModalsService) {}

  public openStageMarksTree(tree: LaborPredictionStageMarkErrorTreeProjectModel[]): void {
    this.modalsService.open<
      LaborPredictionStageMarkErrorTreeModalComponent,
      LaborPredictionStageMarkErrorTreeProjectModel[],
      null
    >(LaborPredictionStageMarkErrorTreeModalComponent, {
      hasBackdrop: true,
      closeOnBackdropClick: true,
      data: tree
    });
  }
}
