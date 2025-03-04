import { ChangeDetectionStrategy, Component, OnDestroy } from '@angular/core';
import { MatDialog } from '@angular/material/dialog';
import { paginationHackParams } from '@app/constants/pagination-hack';
import { DocumentInfoModel } from '@app/declarations';
import { AttachDocumentComponent } from '@app/dialogs';
import { repeatLastValueWhen } from '@app/functions/rxjs-operators/repeat-last-value-when';
import { requestWrapper } from '@app/functions/rxjs-operators/request-wrapper';
import { AlertService, StagesRequestsService } from '@app/services';
import { SelectedProjectService } from '@app/services/selected-project.service';
import { SelectedStageService } from '@app/services/selected-stage.service';
import { StagesTreeActsUpdatesService } from '@app/services/stages-tree-acts-updates.service';
import { BehaviorSubject, combineLatest, Observable, Subject } from 'rxjs';
import { filter, first, map, shareReplay, switchMap, takeUntil, tap } from 'rxjs/operators';

@Component({
  selector: 'app-documents-card',
  templateUrl: './documents-card.component.html',
  styleUrls: ['./documents-card.component.scss'],
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class DocumentsCardComponent implements OnDestroy {
  private readonly selectedProjectId$: Observable<string> = this.selectedProjectService.selectedProjectId$;
  private readonly selectedStageId$: Observable<string> = this.selectedStageService.selectedStageId$;
  public readonly documents$: Observable<DocumentInfoModel[]>;
  public readonly isLoading$: BehaviorSubject<boolean> = new BehaviorSubject(true);
  public readonly isEmpty$: BehaviorSubject<boolean> = new BehaviorSubject(true);

  private readonly unsubscribe$: Subject<void> = new Subject<void>();
  private readonly reload$: Subject<void> = new Subject();

  constructor(
    private readonly stagesRequestsService: StagesRequestsService,
    private readonly dialog: MatDialog,
    private readonly alertService: AlertService,
    private readonly selectedProjectService: SelectedProjectService,
    private readonly selectedStageService: SelectedStageService,
    private readonly stagesTreeActsUpdatesService: StagesTreeActsUpdatesService
  ) {
    this.documents$ = this.selectedStageId$.pipe(
      takeUntil(this.unsubscribe$),
      repeatLastValueWhen(this.reload$),
      tap(() => this.isLoading$.next(true)),
      switchMap(id => requestWrapper(this.stagesRequestsService.getDocuments(id, paginationHackParams))),
      tap(documents => {
        this.isLoading$.next(false);
        this.isEmpty$.next(documents.length === 0);
      }),
      shareReplay(1)
    );

    this.documents$.subscribe(documents => {
      this.stagesTreeActsUpdatesService.documentsUpdates$.next(documents.length);
    });
  }
  public trackByFn(_: number, model: DocumentInfoModel): string {
    return model.id;
  }

  public ngOnDestroy(): void {
    this.unsubscribe$.next();
    this.unsubscribe$.complete();
  }

  public openAttachDocumentsDialog(): void {
    const attachDocuments: (stageId: any, documents: any) => Observable<DocumentInfoModel[]> = (
      stageId,
      documents
    ): Observable<DocumentInfoModel[]> => {
      const documentIds: any = documents.map(document => document.id);
      return this.stagesRequestsService.postAttachDocuments(stageId, ...documentIds);
    };

    const openEditDialog: (stageId: any, projectId: any) => Observable<DocumentInfoModel[]> = (
      stageId,
      projectId
    ): Observable<DocumentInfoModel[]> =>
      this.documents$.pipe(
        first(),
        map((selectedDocuments: DocumentInfoModel[]) => ({
          projectId,
          selectedDocuments
        })),
        map(data => this.dialog.open(AttachDocumentComponent, { data })),
        switchMap(dialog => dialog.afterClosed()),
        filter((x: DocumentInfoModel[]) => x.length > 0),
        switchMap(documents => attachDocuments(stageId, documents))
      );

    combineLatest([this.selectedStageId$, this.selectedProjectId$])
      .pipe(
        first(),
        switchMap(([stageId, projectId]) => openEditDialog(stageId, projectId)),
        tap(() => this.reload$.next())
      )
      .subscribe({
        next: (): void => this.alertService.success('Список документов изменен'),
        error: (error): void => this.alertService.error(error.message, error.status)
      });
  }
}
