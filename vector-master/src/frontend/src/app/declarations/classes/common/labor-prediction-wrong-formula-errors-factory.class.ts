import {
  LaborPredictionCannotCalculateFormulaErrorContentModel,
  LaborPredictionContainsNonexistentVariableNamesFormulaErrorContentModel,
  LaborPredictionContainsNotAllEnabledVariableNamesFormulaErrorContentModel,
  LaborPredictionInvalidCharactersFormulaErrorContentModel,
  LaborPredictionParseFormulaErrorContentModel,
  LaborPredictionWrongFormulaErrorModel
} from '@app/declarations/models';
import {
  getFormattedTranslationKey,
  isLaborPredictionCannotCalculateFormulaError,
  isLaborPredictionContainsNonexistentVariableNamesFormulaError,
  isLaborPredictionContainsNotAllEnabledVariableNamesFormulaError,
  isLaborPredictionInvalidCharactersFormulaError,
  isLaborPredictionNotSetFormulaError,
  isLaborPredictionParseFormulaError
} from '@app/functions';
import { TranslateService } from '@ngx-translate/core';
import { forkJoin, Observable, of } from 'rxjs';
import { map } from 'rxjs/operators';

export class LaborPredictionWrongFormulaErrorsFactory {
  private readonly wrongFormulaErrorsKey: string = 'WRONG_FORMULA_ERROR_TYPE';

  constructor(
    private readonly translateService: TranslateService,
    private readonly wrongFormulaErrors: LaborPredictionWrongFormulaErrorModel[],
    private readonly parentTranslationKey: string
  ) {}

  public getErrorTextList(): Observable<string[]> {
    const errorTextObservableList: Observable<
      string
    >[] = this.wrongFormulaErrors.map((wrongFormulaError: LaborPredictionWrongFormulaErrorModel) =>
      this.getErrorText(wrongFormulaError)
    );
    return Object.is(errorTextObservableList.length, 0) ? of([]) : forkJoin(errorTextObservableList);
  }

  private getErrorText(wrongFormulaError: LaborPredictionWrongFormulaErrorModel): Observable<string> {
    if (isLaborPredictionNotSetFormulaError(wrongFormulaError)) {
      return this.getNotSetFormulaError(wrongFormulaError);
    }
    if (isLaborPredictionParseFormulaError(wrongFormulaError)) {
      return this.getParseFormulaError(wrongFormulaError);
    }
    if (isLaborPredictionInvalidCharactersFormulaError(wrongFormulaError)) {
      return this.getLaborPredictionInvalidCharactersFormulaError(wrongFormulaError);
    }
    if (isLaborPredictionContainsNonexistentVariableNamesFormulaError(wrongFormulaError)) {
      return this.getLaborPredictionContainsNonexistentVariableNamesFormulaError(wrongFormulaError);
    }
    if (isLaborPredictionContainsNotAllEnabledVariableNamesFormulaError(wrongFormulaError)) {
      return this.getLaborPredictionContainsNotAllEnabledVariableNamesFormulaError(wrongFormulaError);
    }
    if (isLaborPredictionCannotCalculateFormulaError(wrongFormulaError)) {
      return this.getLaborPredictionCannotCalculateFormulaError(wrongFormulaError);
    }
    return of('');
  }

  private getNotSetFormulaError(wrongFormulaError: LaborPredictionWrongFormulaErrorModel<{}>): Observable<string> {
    return this.translateService.get(
      getFormattedTranslationKey(`${this.parentTranslationKey}.${this.wrongFormulaErrorsKey}.${wrongFormulaError.type}`)
    );
  }

  private getParseFormulaError(
    wrongFormulaError: LaborPredictionWrongFormulaErrorModel<LaborPredictionParseFormulaErrorContentModel>
  ): Observable<string> {
    return this.translateService.get(
      getFormattedTranslationKey(`${this.parentTranslationKey}.${this.wrongFormulaErrorsKey}.${wrongFormulaError.type}`)
    );
  }

  private getLaborPredictionInvalidCharactersFormulaError(
    wrongFormulaError: LaborPredictionWrongFormulaErrorModel<LaborPredictionInvalidCharactersFormulaErrorContentModel>
  ): Observable<string> {
    return this.translateService
      .get(
        getFormattedTranslationKey(
          `${this.parentTranslationKey}.${this.wrongFormulaErrorsKey}.${wrongFormulaError.type}`
        )
      )
      .pipe(map((errorText: string) => `${errorText} (${wrongFormulaError.content.invalidCharacters.join(', ')})`));
  }

  private getLaborPredictionContainsNonexistentVariableNamesFormulaError(
    wrongFormulaError: LaborPredictionWrongFormulaErrorModel<
      LaborPredictionContainsNonexistentVariableNamesFormulaErrorContentModel
    >
  ): Observable<string> {
    return this.translateService
      .get(
        getFormattedTranslationKey(
          `${this.parentTranslationKey}.${this.wrongFormulaErrorsKey}.${wrongFormulaError.type}`
        )
      )
      .pipe(
        map((errorText: string) => `${errorText} (${wrongFormulaError.content.nonexistentVariableNames.join(', ')})`)
      );
  }

  private getLaborPredictionContainsNotAllEnabledVariableNamesFormulaError(
    wrongFormulaError: LaborPredictionWrongFormulaErrorModel<
      LaborPredictionContainsNotAllEnabledVariableNamesFormulaErrorContentModel
    >
  ): Observable<string> {
    return this.translateService
      .get(
        getFormattedTranslationKey(
          `${this.parentTranslationKey}.${this.wrongFormulaErrorsKey}.${wrongFormulaError.type}`
        )
      )
      .pipe(map((errorText: string) => `${errorText} (${wrongFormulaError.content.requiredVariableNames.join(', ')})`));
  }

  private getLaborPredictionCannotCalculateFormulaError(
    wrongFormulaError: LaborPredictionWrongFormulaErrorModel<LaborPredictionCannotCalculateFormulaErrorContentModel>
  ): Observable<string> {
    return this.translateService.get(
      getFormattedTranslationKey(`${this.parentTranslationKey}.${this.wrongFormulaErrorsKey}.${wrongFormulaError.type}`)
    );
  }
}
