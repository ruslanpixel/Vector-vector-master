import { ChangeDetectionStrategy, Component, OnDestroy } from '@angular/core';
import { MatDialog } from '@angular/material/dialog';
import { paginationHackParams } from '@app/constants/pagination-hack';
import { DocumentWithRelationModel, ExpenseModel, IncomeModel } from '@app/declarations';
import { CreateIncomeComponent, IncomeDialogModel } from '@app/dialogs';
import { notNil } from '@app/functions/rxjs-operators/not-nil';
import { repeatLastValueWhen } from '@app/functions/rxjs-operators/repeat-last-value-when';
import { requestWrapper } from '@app/functions/rxjs-operators/request-wrapper';
import { StageEconomicService } from '@app/sections/project-stage-page/services/stage-economic.service';
import { LiveUpdatesService } from '@app/sections/project-stages-page/services/live-updates.service';
import { AlertService, IncomesRequestsService, ProjectsRequestsService } from '@app/services';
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
  selector: 'app-incomes-card',
  templateUrl: './incomes-card.component.html',
  styleUrls: ['./incomes-card.component.scss'],
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class IncomesCardComponent implements OnDestroy {
  private readonly unsubscribe$: Subject<void> = new Subject<void>();
  private readonly reload$: Subject<void> = new Subject();
  private readonly selectedStageId$: Observable<string | null>;
  private readonly selectedProjectId$: Observable<string>;

  public readonly empty$: Observable<boolean>;
  public readonly loading$: BehaviorSubject<boolean> = new BehaviorSubject(true);
  public readonly incomes$: Observable<IncomeModel[]>;
  public readonly currency$: Observable<string>;

  public readonly stageLabel$: Observable<string>;
  public readonly stageCost$: Observable<number>;
  public readonly totalIncomes$: Observable<number>;
  public readonly balance$: Observable<number>;

  constructor(
    private readonly selectedStageService: SelectedStageService,
    private readonly selectedProjectService: SelectedProjectService,
    private readonly incomesRequestsService: IncomesRequestsService,
    private readonly stageEconomicService: StageEconomicService,
    private readonly dialog: MatDialog,
    private readonly alertService: AlertService,
    private readonly liveUpdatesService: LiveUpdatesService,
    private readonly stagesTreeActsUpdatesService: StagesTreeActsUpdatesService,
    private readonly projectsRequestsService: ProjectsRequestsService
  ) {
    this.selectedStageId$ = this.selectedStageService.selectedStageId$;
    this.selectedProjectId$ = this.selectedProjectService.selectedProjectId$;
    this.currency$ = this.selectedProjectService.currency$;

    this.stageLabel$ = this.selectedStageService.selectedStageLabel$;
    this.stageCost$ = this.stageEconomicService.economicData$.pipe(
      notNil(),
      map(data => data.cost),
      startWith(0)
    );

    this.totalIncomes$ = this.stageEconomicService.economicData$.pipe(
      notNil(),
      map(data => data.totalCostOfActs),
      startWith(0)
    );

    this.balance$ = this.stageEconomicService.economicData$.pipe(
      notNil(),
      map(data => data.balance),
      startWith(0)
    );

    this.incomes$ = this.selectedStageId$.pipe(
      takeUntil(this.unsubscribe$),
      notNil(),
      repeatLastValueWhen(this.reload$),
      tap(() => this.loading$.next(true)),
      switchMap(id =>
        requestWrapper(
          this.incomesRequestsService.getAll({
            ...paginationHackParams,
            stageId: id
          })
        )
      ),
      tap(() => this.loading$.next(false)),
      shareReplay(1)
    );

    this.incomes$.subscribe(incomes => {
      this.stagesTreeActsUpdatesService.incomesUpdates$.next(incomes.length);
    });

    this.empty$ = this.incomes$.pipe(map(expenses => expenses.length === 0));

    this.liveUpdatesService.dataUpdated$.pipe(takeUntil(this.unsubscribe$)).subscribe(() => this.reload$.next());
  }

  public ngOnDestroy(): void {
    this.unsubscribe$.next();
    this.unsubscribe$.complete();
  }

  public openIncomeDialog(income: IncomeModel): void {
    const detachAllDocuments: (model: IncomeModel) => Observable<void> = (model: IncomeModel): Observable<void> => {
      const documentIds: string[] = model.documents.map(document => document.id);
      return this.incomesRequestsService.postDetachDocuments(model.id, ...documentIds);
    };

    const attachAllDocuments: (model: IncomeModel) => Observable<void> = (model: IncomeModel): Observable<void> => {
      const documentIds: string[] = model.documents.map(document => document.id);
      return this.incomesRequestsService.postAttachDocuments(model.id, ...documentIds);
    };

    const putRequest: (changedModel: any) => Observable<void> = (changedModel: any): Observable<void> =>
      concat(
        detachAllDocuments(income),
        attachAllDocuments(changedModel),
        this.incomesRequestsService.put(changedModel)
      ).pipe(last());

    const postRequest: (model: any) => Observable<void> = (model): Observable<void> =>
      this.selectedStageId$.pipe(
        first(),
        switchMap((stageId: string) => this.incomesRequestsService.post(model, stageId)),
        switchMap((backendModel: IncomeModel) =>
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

    const dialodData$: Observable<IncomeDialogModel> = documents$.pipe(
      map((projectDocuments: DocumentWithRelationModel[]) => ({
        income,
        projectDocuments
      }))
    );

    const dialogResult$: Observable<any> = dialodData$.pipe(
      map(data => this.dialog.open(CreateIncomeComponent, { data })),
      switchMap(dialog => dialog.afterClosed()),
      notNil()
    );

    dialogResult$
      .pipe(
        switchMap(result => (income === null ? postRequest(result) : putRequest(result))),
        tap(() => this.reload$.next()),
        mapTo(void 0)
      )
      .subscribe({
        error: (error): void => this.alertService.error(error.message, error.status)
      });
  }

  public deleteIncome(incomeId: string): void {
    this.incomesRequestsService.delete(incomeId).subscribe(() => this.reload$.next());
  }

  public trackByFn(_: number, model: ExpenseModel): string {
    return model.id;
  }
}
