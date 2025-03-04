import { ChangeDetectionStrategy, Component, OnDestroy } from '@angular/core';
import { MatDialog } from '@angular/material/dialog';
import { paginationHackParams } from '@app/constants/pagination-hack';
import { DocumentWithRelationModel, ExpenseModel } from '@app/declarations';
import { CreateExpensesComponent, ExpenseDialogModel } from '@app/dialogs';
import { notNil } from '@app/functions/rxjs-operators/not-nil';
import { repeatLastValueWhen } from '@app/functions/rxjs-operators/repeat-last-value-when';
import { requestWrapper } from '@app/functions/rxjs-operators/request-wrapper';
import { StageEconomicService } from '@app/sections/project-stage-page/services/stage-economic.service';
import { LiveUpdatesService } from '@app/sections/project-stages-page/services/live-updates.service';
import { AlertService, ExpensesRequestsService, ProjectsRequestsService } from '@app/services';
import { SelectedProjectService } from '@app/services/selected-project.service';
import { SelectedStageService } from '@app/services/selected-stage.service';
import { StagesTreeActsUpdatesService } from '@app/services/stages-tree-acts-updates.service';
import { BehaviorSubject, concat, from, Observable, Subject } from 'rxjs';
import {
  distinct,
  first,
  last,
  map,
  mapTo,
  shareReplay,
  startWith,
  switchMap,
  take,
  takeUntil,
  tap,
  toArray
} from 'rxjs/operators';

/** @todo refactoring */

@Component({
  selector: 'app-expenses-card',
  templateUrl: './expenses-card.component.html',
  styleUrls: ['./expenses-card.component.scss'],
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class ExpensesCardComponent implements OnDestroy {
  private readonly unsubscribe$: Subject<void> = new Subject<void>();
  private readonly reload$: Subject<void> = new Subject();
  private readonly selectedProjectId$: Observable<string>;
  private readonly selectedStageId$: Observable<string | null>;

  public readonly empty$: Observable<boolean>;
  public readonly loading$: BehaviorSubject<boolean> = new BehaviorSubject(true);
  public readonly expenses$: Observable<ExpenseModel[]>;
  public readonly currency$: Observable<string>;
  public readonly workingGroupCosts$: Observable<number>;
  public readonly travelExpenses$: Observable<number>;
  public readonly counterPartiesExpenses$: Observable<number>;
  public readonly totalExpenses$: Observable<number>;

  constructor(
    private readonly selectedStageService: SelectedStageService,
    private readonly selectedProjectService: SelectedProjectService,
    private readonly expensesRequestsService: ExpensesRequestsService,
    private readonly stageEconomicService: StageEconomicService,
    private readonly dialog: MatDialog,
    private readonly alertService: AlertService,
    private readonly liveUpdatesService: LiveUpdatesService,
    private readonly stagesTreeActsUptdatesService: StagesTreeActsUpdatesService,
    private readonly projectsRequestsService: ProjectsRequestsService
  ) {
    this.selectedStageId$ = this.selectedStageService.selectedStageId$;
    this.selectedProjectId$ = this.selectedProjectService.selectedProjectId$;
    this.currency$ = this.selectedProjectService.currency$;

    this.expenses$ = this.selectedStageId$.pipe(
      takeUntil(this.unsubscribe$),
      notNil(),
      repeatLastValueWhen(this.reload$),
      tap(() => this.loading$.next(true)),
      switchMap(id =>
        requestWrapper(
          this.expensesRequestsService.getAll({
            ...paginationHackParams,
            stageId: id
          })
        )
      ),
      tap(() => this.loading$.next(false)),
      shareReplay(1)
    );

    this.expenses$.subscribe(expenses => {
      this.stagesTreeActsUptdatesService.expensesUpdates$.next(expenses.length);
    });

    this.empty$ = this.expenses$.pipe(map(expenses => expenses.length === 0));

    this.workingGroupCosts$ = this.stageEconomicService.economicData$.pipe(
      notNil(),
      map(data => data.workingGroupCosts),
      startWith(0)
    );

    this.travelExpenses$ = this.stageEconomicService.economicData$.pipe(
      notNil(),
      map(data => data.travelExpenses),
      startWith(0)
    );

    this.counterPartiesExpenses$ = this.stageEconomicService.economicData$.pipe(
      notNil(),
      map(data => data.subcontractingCosts),
      startWith(0)
    );

    this.totalExpenses$ = this.stageEconomicService.economicData$.pipe(
      notNil(),
      map(data => data.totalExpenses),
      startWith(0)
    );

    this.liveUpdatesService.dataUpdated$.pipe(takeUntil(this.unsubscribe$)).subscribe(() => this.reload$.next());
  }

  public ngOnDestroy(): void {
    this.unsubscribe$.next();
    this.unsubscribe$.complete();
  }

  public openExpenseDialog(expense: ExpenseModel | null): void {
    const detachAllDocuments: (model: ExpenseModel) => Observable<void> = (model: ExpenseModel): Observable<void> => {
      const documentIds: string[] = model.documents.map(document => document.id);
      return this.expensesRequestsService.postDetachDocuments(model.id, ...documentIds);
    };

    const attachAllDocuments: (model: ExpenseModel) => Observable<void> = (model: ExpenseModel): Observable<void> => {
      const documentIds: string[] = model.documents.map(document => document.id);
      return this.expensesRequestsService.postAttachDocuments(model.id, ...documentIds);
    };

    const putRequest: (changedModel: any) => Observable<void> = (changedModel): Observable<void> =>
      concat(
        detachAllDocuments(expense),
        attachAllDocuments(changedModel),
        this.expensesRequestsService.put(changedModel)
      ).pipe(last());

    const postRequest: (model: any) => Observable<void> = (model): Observable<void> =>
      this.selectedStageId$.pipe(
        first(),
        switchMap(stageId => this.expensesRequestsService.post(model, stageId)),
        switchMap(backendModel =>
          attachAllDocuments({
            ...model,
            id: backendModel.id
          })
        )
      );

    const documents$: Observable<DocumentWithRelationModel[]> = this.selectedProjectId$.pipe(
      take(1),
      switchMap(projectId => this.projectsRequestsService.getAllDocuments(projectId)),
      map(httpResponse => httpResponse.body),
      switchMap(documents => from(documents)),
      distinct(document => document.id),
      toArray()
    );

    const dialodData$: Observable<ExpenseDialogModel> = documents$.pipe(
      map(projectDocuments => ({
        expense,
        projectDocuments
      }))
    );

    const dialogResult$: Observable<any> = dialodData$.pipe(
      map(data => this.dialog.open(CreateExpensesComponent, { data })),
      switchMap(dialog => dialog.afterClosed()),
      notNil()
    );

    dialogResult$
      .pipe(
        switchMap(result => (expense === null ? postRequest(result) : putRequest(result))),
        tap(() => this.reload$.next()),
        mapTo(void 0)
      )
      .subscribe({
        error: (error): void => this.alertService.error(error.message, error.status)
      });
  }

  public deleteExpense(expenseId: string): void {
    this.expensesRequestsService.delete(expenseId).subscribe(() => this.reload$.next());
  }

  public trackByFn(_: number, model: ExpenseModel): string {
    return model.id;
  }
}
