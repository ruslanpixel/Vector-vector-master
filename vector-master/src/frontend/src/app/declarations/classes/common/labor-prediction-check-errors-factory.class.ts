import { LaborPredictionErrorText } from '@app/declarations/interfaces';
import {
  getFormattedTranslationKey,
  isLaborPredictionSamplesWithEmptyParametersError,
  isLaborPredictionTooFewSamplesError,
  isLaborPredictionWrongFormulaError
} from '@app/functions';
import { TranslateService } from '@ngx-translate/core';
import { forkJoin, Observable, of } from 'rxjs';
import { map, take } from 'rxjs/operators';

import {
  LaborPredictionCheckErrorModel,
  LaborPredictionSamplesWithEmptyParametersErrorContentModel,
  LaborPredictionTooFewSamplesErrorContentModel,
  LaborPredictionWrongFormulaErrorContentModel,
  LaborPredictionWrongFormulaErrorModel
} from '../../models';
import { LaborPredictionWrongFormulaErrorsFactory } from './labor-prediction-wrong-formula-errors-factory.class';

export class LaborPredictionCheckErrorsFactory {
  private readonly checkErrorsKey: string = 'LABOR_PREDICTION_CHECK_ERROR_TYPE';

  constructor(
    private readonly translateService: TranslateService,
    private readonly checkErrors: LaborPredictionCheckErrorModel[]
  ) {}

  public getErrorTextDetailList(): Observable<LaborPredictionErrorText[]> {
    const errorTextObservableList: Observable<
      LaborPredictionErrorText
    >[] = this.checkErrors.map((checkError: LaborPredictionCheckErrorModel) => this.getErrorTextDetail(checkError));
    return Object.is(errorTextObservableList.length, 0) ? of([]) : forkJoin(errorTextObservableList);
  }

  private getErrorTextDetail(checkError: LaborPredictionCheckErrorModel): Observable<LaborPredictionErrorText> {
    if (isLaborPredictionTooFewSamplesError(checkError)) {
      return this.getTooFewSamplesErrors(checkError).pipe(
        map((errorText: string) => ({
          type: checkError.type,
          text: errorText,
          children: [],
          content: checkError.content
        }))
      );
    }

    if (isLaborPredictionSamplesWithEmptyParametersError(checkError)) {
      return this.getSamplesWithEmptyParametersError(checkError).pipe(
        map((errorText: string) => ({
          type: checkError.type,
          text: errorText,
          children: [],
          content: checkError.content
        }))
      );
    }

    if (isLaborPredictionWrongFormulaError(checkError)) {
      return this.getWrongFormulaErrorDetail(checkError);
    }

    return of({
      type: null,
      text: '',
      children: [],
      content: null
    });
  }

  private getTooFewSamplesErrors(
    checkError: LaborPredictionCheckErrorModel<LaborPredictionTooFewSamplesErrorContentModel>
  ): Observable<string> {
    return this.translateService.get(
      getFormattedTranslationKey(`${this.checkErrorsKey}.${checkError.type}`),
      checkError.content
    );
  }

  private getSamplesWithEmptyParametersError(
    checkError: LaborPredictionCheckErrorModel<LaborPredictionSamplesWithEmptyParametersErrorContentModel>
  ): Observable<string> {
    return this.translateService.get(getFormattedTranslationKey(`${this.checkErrorsKey}.${checkError.type}`));
  }

  private getWrongFormulaError(
    checkError: LaborPredictionCheckErrorModel<LaborPredictionWrongFormulaErrorContentModel>
  ): Observable<string> {
    return this.translateService.get(getFormattedTranslationKey(`${this.checkErrorsKey}.${checkError.type}`));
  }

  private getWrongFormulaErrorDetail(
    markParametersCheckError: LaborPredictionCheckErrorModel<LaborPredictionWrongFormulaErrorContentModel>
  ): Observable<LaborPredictionErrorText> {
    const childErrors: LaborPredictionWrongFormulaErrorModel[] = markParametersCheckError.content.errors;

    const childErrorsFactory: LaborPredictionWrongFormulaErrorsFactory = new LaborPredictionWrongFormulaErrorsFactory(
      this.translateService,
      childErrors,
      this.checkErrorsKey
    );

    const errorText$: Observable<string> = this.getWrongFormulaError(markParametersCheckError);
    const childErrorTextList$: Observable<string[]> = childErrorsFactory.getErrorTextList().pipe(take(1));

    return forkJoin([errorText$, childErrorTextList$]).pipe(
      map(([errorText, childErrorTextList]: [string, string[]]) => {
        const childErrorTexDetailtList: LaborPredictionErrorText[] = childErrorTextList.map(
          (childErrorText: string, index: number) => ({
            type: childErrors[index].type,
            text: childErrorText,
            children: [],
            content: childErrors[index].content
          })
        );

        return {
          type: markParametersCheckError.type,
          text: errorText,
          children: childErrorTexDetailtList,
          content: markParametersCheckError.content
        };
      })
    );
  }
}
