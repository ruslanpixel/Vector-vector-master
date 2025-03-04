import { ChangeDetectionStrategy, Component, OnDestroy, ViewEncapsulation } from '@angular/core';
import { FormControl, FormGroup } from '@angular/forms';
import { MatDialog } from '@angular/material/dialog';
import { SafeUrl } from '@angular/platform-browser';
import {
  CounterPartModel,
  DocumentInfoModel,
  ProjectModel,
  ProjectsFilterModel,
  UserShortModel,
  ValuePair
} from '@app/declarations';
import { CreateProjectDialogComponent, CreateProjectDialogModel } from '@app/dialogs';
import { EditImageDialogComponent } from '@app/dialogs/edit-image-dialog/edit-image-dialog.component';
import { getMultiwordExp, getUserTextRepresentation, isNullOrUndefined, notNil } from '@app/functions';
import { AlertService, CounterPartiesRequestsService, ProjectsRequestsService } from '@app/services';
import { FormattedDatePipe } from '@app/shared/pipes';
import { CounterpartiesState, UsersState } from '@app/stores';
import { Store } from '@ngxs/store';
import { Guid } from 'guid-typescript';
import { BehaviorSubject, combineLatest, empty, forkJoin, iif, Observable, Subject } from 'rxjs';
import {
  catchError,
  debounceTime,
  distinctUntilChanged,
  first,
  map,
  switchMap,
  take,
  takeUntil,
  tap
} from 'rxjs/operators';

import { ProjectsFilterService } from './services/projects-filter.service';
import { ProjectsStorageService } from './services/projects-storage.service';

enum ViewMode {
  tiles = 'tiles',
  list = 'list'
}

interface ProjectWithFilesModel extends ProjectModel {
  attachedFiles: DocumentInfoModel[];
  detachedFiles: DocumentInfoModel[];
}

@Component({
  selector: 'app-projects-page',
  templateUrl: './projects-page.component.html',
  styleUrls: ['./projects-page.component.scss'],
  encapsulation: ViewEncapsulation.Emulated,
  changeDetection: ChangeDetectionStrategy.OnPush,
  providers: [ProjectsStorageService, ProjectsFilterService]
})
export class ProjectsPageComponent implements OnDestroy {
  public readonly projects$: Observable<ProjectModel[]>;
  public readonly isLoading$: Observable<boolean> = this.projectsStorageService.isLoading$;
  public readonly isEmpty$: BehaviorSubject<boolean> = new BehaviorSubject<boolean>(true);
  public readonly managers$: Observable<ValuePair[]>;
  public readonly counterParties$: Observable<ValuePair[]>;

  public readonly filterForm: FormGroup;
  public readonly viewModeEnum: typeof ViewMode = ViewMode;

  public viewMode: ViewMode = ViewMode.tiles;

  private readonly unsubscribe$: Subject<void> = new Subject<void>();

  private static readonly sessionStorageViewModeKey: string = 'projects-page-view-mode';

  constructor(
    private readonly projectsRequestsService: ProjectsRequestsService,
    private readonly counterPartiesRequestsService: CounterPartiesRequestsService,
    private readonly matDialog: MatDialog,
    private readonly alertService: AlertService,
    private readonly projectsStorageService: ProjectsStorageService,
    private readonly projectsFilterService: ProjectsFilterService,
    private readonly store: Store
  ) {
    this.counterParties$ = this.store.select(CounterpartiesState).pipe(
      first(),
      map((counterParties: CounterPartModel[]) =>
        counterParties.map((counterParty: CounterPartModel) => ({
          id: counterParty.id,
          value: !isNullOrUndefined(counterParty.fullName) ? counterParty.fullName : counterParty.description
        }))
      )
    );

    this.filterForm = new FormGroup({
      search: new FormControl(),
      counterPart: new FormControl(),
      projectManager: new FormControl()
    });

    const filterChanges$: Observable<ProjectsFilterModel> = this.filterForm.valueChanges.pipe(
      takeUntil(this.unsubscribe$),
      debounceTime(300)
    );

    filterChanges$
      .pipe(
        map(filterValues => filterValues.search),
        distinctUntilChanged()
      )
      .subscribe(searchValue => {
        this.projectsFilterService.searchValue$.next(searchValue);
      });

    this.projects$ = combineLatest([
      this.projectsStorageService.data$,
      filterChanges$,
      this.store.select(UsersState)
    ]).pipe(
      takeUntil(this.unsubscribe$),
      map(([projects, filterValues, users]: [ProjectModel[], ProjectsFilterModel, UserShortModel[]]) => {
        const searchFilterString: string = filterValues.search;
        const selectedCustomerId: string = filterValues.counterPart;
        const selectedProjectManagerId: string = filterValues.projectManager;

        this.projectsFilterService.setSessionStorage(filterValues);

        let searchFilterDataExp: string = '';

        if (!isNullOrUndefined(searchFilterString)) {
          searchFilterDataExp = getMultiwordExp(searchFilterString);
        }
        const formattedDatePipe: FormattedDatePipe = new FormattedDatePipe('ru');
        const regexp: RegExp = new RegExp(searchFilterDataExp, 'gui');

        return projects.filter((project: ProjectModel) => {
          const createdBy: UserShortModel = users.find((user: UserShortModel) => user.id === project.createdById);
          const projectManager: UserShortModel = users.find(
            (user: UserShortModel) => user.id === project.projectManagerId
          );

          const fieldsList: string[] = [
            !isNullOrUndefined(project.name) ? project.name : '',
            !isNullOrUndefined(project.contractNumber) ? project.contractNumber : '',
            !isNullOrUndefined(project.createdDate) ? formattedDatePipe.transform(project.createdDate) : '',
            !isNullOrUndefined(project.dateRange.start) ? formattedDatePipe.transform(project.dateRange.start) : '',
            !isNullOrUndefined(project.dateRange.end) ? formattedDatePipe.transform(project.dateRange.end) : '',
            !isNullOrUndefined(project.customer) ? project.customer.fullName : '',
            !isNullOrUndefined(createdBy) ? getUserTextRepresentation(createdBy) : '',
            !isNullOrUndefined(projectManager) ? getUserTextRepresentation(projectManager) : ''
          ];

          const projectHasSubstring: boolean = searchFilterString === '' || fieldsList.join(' ').match(regexp) !== null;
          const customerIsValid: boolean =
            isNullOrUndefined(selectedCustomerId) || project.customer.id === selectedCustomerId;

          const projectManagerIsValid: boolean =
            isNullOrUndefined(selectedProjectManagerId) || project.projectManagerId === selectedProjectManagerId;

          return projectHasSubstring && customerIsValid && projectManagerIsValid;
        });
      }),
      tap(data => this.isEmpty$.next(data.length === 0))
    );

    this.managers$ = combineLatest([this.projects$.pipe(take(1)), this.store.select(UsersState)]).pipe(
      map(([projects, users]: [ProjectModel[], UserShortModel[]]) => {
        const projectManagerIds: string[] = projects.map((project: ProjectModel) => project.projectManagerId);
        return users.reduce((result: ValuePair[], user: UserShortModel) => {
          if (!projectManagerIds.includes(user.id)) {
            return result;
          }
          result.push({
            id: user.id,
            value: getUserTextRepresentation(user)
          });
          return result;
        }, []);
      })
    );

    this.filterForm.setValue(this.projectsFilterService.data);

    const sessionStorageViewMode: ViewMode = sessionStorage.getItem(
      ProjectsPageComponent.sessionStorageViewModeKey
    ) as ViewMode;
    if (!isNullOrUndefined(sessionStorageViewMode)) {
      this.viewMode = sessionStorageViewMode;
    }
  }

  public ngOnDestroy(): void {
    this.unsubscribe$.next();
    this.unsubscribe$.complete();
  }

  public setTilesViewMode(): void {
    sessionStorage.setItem(ProjectsPageComponent.sessionStorageViewModeKey, ViewMode.tiles);
    this.viewMode = ViewMode.tiles;
  }

  public setListViewMode(): void {
    sessionStorage.setItem(ProjectsPageComponent.sessionStorageViewModeKey, ViewMode.list);
    this.viewMode = ViewMode.list;
  }

  public openCreateProjectDialog(): void {
    const fakeId: string = Guid.create().toString();
    const dialogResult$: Observable<ProjectWithFilesModel> = this.matDialog
      .open(CreateProjectDialogComponent)
      .afterClosed();

    dialogResult$
      .pipe(
        notNil(),
        map((project: ProjectWithFilesModel) => {
          return { ...project, id: fakeId, dateRange: { start: project.startDate, end: project.endDate } };
        }),
        switchMap((project: ProjectWithFilesModel) =>
          iif(
            () => project.customer.hasImage,
            this.counterPartiesRequestsService.getImage(project.customer.id).pipe(
              switchMap((customerImage: SafeUrl) => {
                const projectWithImage: ProjectModel = {
                  ...project,
                  imageUrl: customerImage
                };
                this.projectsStorageService.add(projectWithImage);
                return this.projectsRequestsService.post(projectWithImage).pipe(
                  switchMap((serverProject: ProjectModel) => {
                    this.projectsStorageService.update(fakeId, serverProject);
                    const attachedFileIds: string[] = project.attachedFiles.map((file: DocumentInfoModel) => file.id);
                    return this.projectsRequestsService.postAttachDocuments(serverProject.id, attachedFileIds);
                  })
                );
              })
            ),
            this.projectsRequestsService.post(project).pipe(
              switchMap((serverProject: ProjectModel) => {
                this.projectsStorageService.add(project);
                this.projectsStorageService.update(fakeId, serverProject);
                const attachedFileIds: string[] = project.attachedFiles.map((file: DocumentInfoModel) => file.id);
                return this.projectsRequestsService.postAttachDocuments(serverProject.id, attachedFileIds);
              })
            )
          )
        ),
        catchError(() => {
          this.projectsStorageService.remove(fakeId);
          throw 'Не удалось добавить проект' as string;
        })
      )
      .subscribe({
        error: (message: string): void => this.alertService.error(message)
      });
  }

  public openEditProjectDialog(data: ProjectModel): void {
    const savedProject: ProjectModel = { ...data };
    const dialogResult$: Observable<ProjectWithFilesModel> = forkJoin([
      this.projectsRequestsService.get(data.id),
      this.projectsRequestsService.getDocuments(data.id)
    ]).pipe(
      switchMap(([project, documents]) => {
        const dialogData: CreateProjectDialogModel = { project, documents };
        return this.matDialog.open(CreateProjectDialogComponent, { data: dialogData }).afterClosed();
      }),
      catchError(() => {
        throw 'Не удалось открыть проект' as string;
      })
    );

    dialogResult$
      .pipe(
        notNil(),
        switchMap(project => {
          project.dateRange = {
            start: project.startDate,
            end: project.endDate
          };
          this.projectsStorageService.update(project.id, project);
          return this.projectsRequestsService.put(project).pipe(
            switchMap(() => {
              const documentsRequests: Observable<void>[] = [];
              if (project.attachedFiles.length > 0) {
                const attachedFileIds: string[] = project.attachedFiles.map(file => file.id);
                documentsRequests.push(this.projectsRequestsService.postAttachDocuments(project.id, attachedFileIds));
              }
              if (project.detachedFiles.length > 0) {
                const detachedFileIds: string[] = project.detachedFiles.map(file => file.id);
                documentsRequests.push(this.projectsRequestsService.postDetachDocuments(project.id, detachedFileIds));
              }
              return forkJoin(documentsRequests);
            }),
            catchError(() => {
              this.projectsStorageService.update(project.id, savedProject);
              throw 'Не удалось изменить проект' as string;
            })
          );
        })
      )
      .subscribe({
        error: (message: string): void => this.alertService.error(message)
      });
  }

  public openProjectImageEditingDialog(project: ProjectModel): void {
    const dialogResult$: Observable<boolean> = this.matDialog
      .open(EditImageDialogComponent, {
        data: (file: File) => this.projectsRequestsService.putImage(project.id, file)
      })
      .afterClosed();

    dialogResult$
      .pipe(
        notNil(),
        switchMap(success => {
          if (!success) {
            return empty();
          }

          return this.projectsRequestsService.getImage(project.id);
        })
      )
      .subscribe(safeUrl => {
        this.projectsStorageService.update(project.id, {
          imageUrl: safeUrl,
          hasImage: true
        });
      });
  }

  public deleteProjectImage(project: ProjectModel): void {
    const savedImageUrl: SafeUrl = project.imageUrl;
    this.projectsStorageService.update(project.id, {
      imageUrl: undefined,
      hasImage: false
    });
    this.projectsRequestsService.deleteImage(project.id).subscribe({
      error: (): void => {
        this.projectsStorageService.update(project.id, {
          imageUrl: savedImageUrl,
          hasImage: true
        });
        this.alertService.error('Не удалось удалить изображение');
      }
    });
  }

  public clearFilter(): void {
    this.filterForm.reset();
  }
}
