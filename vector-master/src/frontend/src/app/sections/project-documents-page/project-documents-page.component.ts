import { HttpResponse } from '@angular/common/http';
import { ChangeDetectionStrategy, Component, ViewChild, ViewEncapsulation } from '@angular/core';
import { MatDialog } from '@angular/material/dialog';
import { MatPaginator } from '@angular/material/paginator';
import { DocumentInfoModel, DocumentWithRelationModel } from '@app/declarations';
import { NewUploadDocumentComponent } from '@app/dialogs/new-upload-document/new-upload-document.component';
import { notNil } from '@app/functions';
import { AlertService, ProjectsRequestsService } from '@app/services';
import { SelectedProjectService } from '@app/services/selected-project.service';
import { BehaviorSubject, combineLatest, forkJoin, Observable } from 'rxjs';
import { filter, first, map, switchMap } from 'rxjs/operators';

interface PageInfo {
  index: number;
  size: number;
}

@Component({
  selector: 'app-project-documents-page',
  templateUrl: './project-documents-page.component.html',
  styleUrls: ['./project-documents-page.component.scss'],
  encapsulation: ViewEncapsulation.Emulated,
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class ProjectDocumentsPageComponent {
  public readonly defaultPageSize: number = 8;
  public readonly firstPageIndex: number = 0;

  public readonly documents$: Observable<DocumentWithRelationModel[]>;
  public readonly totalItemsCount$: BehaviorSubject<number> = new BehaviorSubject<number>(0);
  public readonly isLoading$: BehaviorSubject<boolean> = new BehaviorSubject<boolean>(true);
  public readonly refresh$: BehaviorSubject<void> = new BehaviorSubject<void>(void 0);
  public readonly currentPageInfo$: BehaviorSubject<PageInfo> = new BehaviorSubject<PageInfo>({
    index: this.firstPageIndex,
    size: this.defaultPageSize
  });

  public readonly projectId$: Observable<string> = this.selectedProjectService.selectedProjectId$;
  public readonly canAdd$: Observable<boolean>;

  public readonly currentPageSize$: Observable<number> = this.currentPageInfo$.pipe(
    map(currentPageInfo => currentPageInfo.size)
  );

  @ViewChild(MatPaginator)
  private readonly paginationElement: MatPaginator;

  constructor(
    private readonly projectsService: ProjectsRequestsService,
    private readonly dialog: MatDialog,
    private readonly alertService: AlertService,
    private readonly selectedProjectService: SelectedProjectService
  ) {
    this.documents$ = combineLatest([this.projectId$, this.currentPageInfo$, this.refresh$]).pipe(
      switchMap(([projectId, currentPageInfo]) => {
        this.isLoading$.next(true);
        return this.projectsService
          .getAllDocuments(projectId, {
            perPage: currentPageInfo.size,
            page: currentPageInfo.index + 1,
            orderBy: 'desc'
          })
          .pipe(
            map((response: HttpResponse<DocumentWithRelationModel[]>) => {
              this.isLoading$.next(false);
              const totalItemsCount: number = Number.parseInt(response.headers.get('pagination-total-items'), 10);
              this.totalItemsCount$.next(totalItemsCount);

              if (currentPageInfo.index !== 0 && response.body.length === 0) {
                currentPageInfo.index--;
                this.currentPageInfo$.next(currentPageInfo);
              }

              return response.body;
            })
          );
      })
    );
  }

  public refreshFirstPage(): void {
    this.currentPageInfo$.pipe(first()).subscribe(currentPageInfo => {
      this.paginationElement.firstPage();
      if (currentPageInfo.index === this.firstPageIndex) {
        this.refresh$.next();
      }
    });
  }

  public refreshDocumentsByPageNumber(pageIndex: number, pageSize: number): void {
    this.currentPageInfo$.next({
      index: pageIndex,
      size: pageSize
    });
  }

  public openAttachDocumentsDialog(): void {
    const dialogResult$: Observable<string[]> = this.dialog
      .open(NewUploadDocumentComponent)
      .afterClosed()
      .pipe(
        notNil(),
        filter((result: DocumentInfoModel[]) => result.length > 0),
        map((documentsList: DocumentInfoModel[]) => documentsList.map((document: DocumentInfoModel) => document.id))
      );

    forkJoin(dialogResult$, this.projectId$.pipe(first()))
      .pipe(
        switchMap(([documentsIdsList, projectId]) =>
          this.projectsService.postSoftDocuments(projectId, documentsIdsList)
        )
      )
      .subscribe({
        next: (): void => {
          this.refreshFirstPage();
          this.alertService.success('Документы успешно добавлены');
        },
        error: (error: HttpResponse<DocumentInfoModel[]>): void => {
          this.alertService.error(error.statusText, error.status.toString());
        }
      });
  }

  public deleteDocument(documentId: string): void {
    this.projectId$
      .pipe(
        first(),
        switchMap(projectId => this.projectsService.deleteSoftDocument(projectId, documentId))
      )
      .subscribe(() => {
        this.refresh$.next();
      });
  }
}
