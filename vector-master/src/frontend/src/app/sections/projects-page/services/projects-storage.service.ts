import { Injectable } from '@angular/core';
import { SafeUrl } from '@angular/platform-browser';
import { CounterPartModel, ProjectModel, Reducer } from '@app/declarations';
import { requestWrapper } from '@app/functions/rxjs-operators/request-wrapper';
import { ProjectsRequestsService } from '@app/services';
import { CounterpartiesState } from '@app/stores';
import { Store } from '@ngxs/store';
import { BehaviorSubject, forkJoin, merge, Observable, of, Subject } from 'rxjs';
import { map, scan, shareReplay, startWith, switchMap, tap } from 'rxjs/operators';

@Injectable()
/** @deprecated remove with old project pages */
export class ProjectsStorageService {
  public readonly data$: Observable<ProjectModel[]>;
  public readonly isLoading$: BehaviorSubject<boolean> = new BehaviorSubject<boolean>(true);

  private readonly actions$: Subject<Reducer<ProjectModel[]>> = new Subject<Reducer<ProjectModel[]>>();

  constructor(private readonly projectsRequestsService: ProjectsRequestsService, private readonly store: Store) {
    const dataOriginal$: Observable<Reducer<ProjectModel[]>> = requestWrapper(
      this.projectsRequestsService.getAll()
    ).pipe(
      switchMap(projects => {
        const imageUrls$: Observable<SafeUrl>[] = projects.map(project => {
          return project.hasImage ? this.projectsRequestsService.getImage(project.id) : of(null);
        });

        const safeUrls$: Observable<SafeUrl[]> = forkJoin(imageUrls$).pipe(startWith([]));

        return forkJoin([of(projects), safeUrls$, this.store.selectOnce(CounterpartiesState)]);
      }),
      map(([projects, safeUrls, counterParties]) => {
        return projects.map(
          (project, index): ProjectModel => ({
            ...project,
            customer: counterParties.find((counterParty: CounterPartModel) => counterParty.id === project.customerId),
            imageUrl: safeUrls[index]
          })
        );
      }),
      tap(() => this.isLoading$.next(false)),
      map(projects => (): ProjectModel[] => projects),
      shareReplay(1)
    );

    this.data$ = merge(dataOriginal$, this.actions$).pipe(
      scan<Reducer<ProjectModel[]>, ProjectModel[]>((storage, reducer): ProjectModel[] => reducer(storage), []),
      shareReplay(1)
    );
  }

  public add(project: ProjectModel): void {
    this.actions$.next((storage: ProjectModel[]) => {
      return [project, ...storage];
    });
  }

  public remove(projectId: string): void {
    this.actions$.next((storage: ProjectModel[]) => {
      return storage.filter(project => project.id !== projectId);
    });
  }

  public update(projectId: string, model: Partial<ProjectModel>): void {
    this.actions$.next((storage: ProjectModel[]) => {
      return storage.map(project => {
        if (project.id === projectId) {
          project = { ...project, ...model };
        }
        return project;
      });
    });
  }
}
