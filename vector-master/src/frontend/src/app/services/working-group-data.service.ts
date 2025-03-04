import { Injectable, OnDestroy } from '@angular/core';
import {
  MarkWithTasksModel,
  Reducer,
  RichMarkWithTasksModel,
  RichTaskModel,
  StageMarkStatus,
  TaskStatus,
  TeamShortModel,
  UpdateMarkTeamsAndDate,
  UpdateStageMarkStatus,
  UpdateTaskStatus,
  UserShortModel
} from '@app/declarations';
import {
  getMultiwordExp,
  getUserTextRepresentation,
  isNonEmptyArray,
  isNullOrUndefined,
  repeatLastValueWhen,
  requestWrapper
} from '@app/functions';
import { SelectedStageService } from '@app/services/selected-stage.service';
import { StagesTreeStorageService } from '@app/services/stages-tree-storage.service';
import { WorkingGroupUpdateDataService } from '@app/services/working-group-update-data.service';
import { TeamsState } from '@app/stores/teams/teams.state';
import { UsersState } from '@app/stores/users/users.state';
import { Store } from '@ngxs/store';
import { BehaviorSubject, combineLatest, forkJoin, merge, Observable, Subject } from 'rxjs';
import { debounceTime, first, map, mapTo, scan, shareReplay, switchMap, takeUntil, tap } from 'rxjs/operators';

import { AddingStageMarksManyService } from './adding-stage-marks-many.service';
import { StagesRequestsService } from './requests/stages-requests.service';

@Injectable({
  providedIn: 'root'
})
/** @deprecated remove with old project pages */
export class WorkingGroupDataService implements OnDestroy {
  public readonly isLoading$: BehaviorSubject<boolean> = new BehaviorSubject<boolean>(true);
  public readonly isEmpty$: BehaviorSubject<boolean> = new BehaviorSubject<boolean>(true);
  public readonly data$: Observable<RichMarkWithTasksModel[]>;
  public readonly filteredData$: Observable<RichMarkWithTasksModel[]>;
  public readonly filterMarksValues$: BehaviorSubject<Set<string>> = new BehaviorSubject<Set<string>>(
    new Set<string>()
  );
  public readonly filterTeamsValues$: BehaviorSubject<Set<string>> = new BehaviorSubject<Set<string>>(
    new Set<string>()
  );
  public readonly searchValue$: BehaviorSubject<string> = new BehaviorSubject<string>('');

  private readonly actions$: Subject<Reducer<RichMarkWithTasksModel[]>> = new Subject<
    Reducer<RichMarkWithTasksModel[]>
  >();
  private readonly unsubscribe$: Subject<void> = new Subject<void>();

  private readonly users$: Observable<UserShortModel[]> = this.store.select(UsersState);

  constructor(
    private readonly stagesRequestsService: StagesRequestsService,
    private readonly selectedStageService: SelectedStageService,
    private readonly stagesTreeStorageService: StagesTreeStorageService,
    private readonly addingStageMarksManyService: AddingStageMarksManyService,
    private readonly workingGroupUpdateDataService: WorkingGroupUpdateDataService,
    private readonly store: Store
  ) {
    const dataOriginal$: Observable<Reducer<
      RichMarkWithTasksModel[]
    >> = this.selectedStageService.selectedStageId$.pipe(
      repeatLastValueWhen(this.addingStageMarksManyService.addedMarks$.pipe(mapTo(void 0))),
      takeUntil(this.unsubscribe$),
      tap(() => this.isLoading$.next(true)),
      switchMap(stageId =>
        forkJoin([
          requestWrapper(this.stagesRequestsService.getWorkingGroupByMarks(stageId)),
          this.users$.pipe(first())
        ])
      ),
      map(([marks, users]) => {
        return (_: RichMarkWithTasksModel[]): RichMarkWithTasksModel[] =>
          marks.map(mark => this.getRichMarkWithTasksModel(mark, users));
      }),
      tap(() => this.isLoading$.next(false)),
      shareReplay(1)
    );

    this.data$ = merge(dataOriginal$, this.actions$).pipe(
      scan(
        (storage: RichMarkWithTasksModel[], reducer: Reducer<RichMarkWithTasksModel[]>): RichMarkWithTasksModel[] =>
          reducer(storage),
        []
      ),
      shareReplay(1)
    );

    this.filteredData$ = combineLatest([
      this.data$,
      this.searchValue$.pipe(debounceTime(300)),
      this.filterMarksValues$,
      this.filterTeamsValues$
    ]).pipe(
      map(WorkingGroupDataService.filterData),
      tap(data => this.isEmpty$.next(data.length === 0)),
      shareReplay(1)
    );

    this.selectedStageService.selectedStageId$.pipe(takeUntil(this.unsubscribe$)).subscribe(() => {
      this.clearSearchValue();
      this.clearFilters();
    });

    this.workingGroupUpdateDataService.updateMarkTeamsAndDate$
      .pipe(takeUntil(this.unsubscribe$))
      .subscribe((updateMarkTeamsAndDate: UpdateMarkTeamsAndDate) => {
        this.updateMark(updateMarkTeamsAndDate.id, updateMarkTeamsAndDate.markDateRange);
        this.updateMarkTeams(updateMarkTeamsAndDate.id, updateMarkTeamsAndDate.teamIds);
      });
    this.workingGroupUpdateDataService.updateTaskStatus$
      .pipe(takeUntil(this.unsubscribe$))
      .subscribe((updateTaskStatus: UpdateTaskStatus) => {
        this.updateTaskStatus(updateTaskStatus.taskId, updateTaskStatus.status);
      });
    this.workingGroupUpdateDataService.updateStageMarkStatus$
      .pipe(takeUntil(this.unsubscribe$))
      .subscribe((updateStageMarkStatus: UpdateStageMarkStatus) => {
        this.updateStageMarkStatus(updateStageMarkStatus.stageMarkId, updateStageMarkStatus.status);
      });
  }

  public ngOnDestroy(): void {
    this.unsubscribe$.next();
    this.unsubscribe$.complete();
  }

  public clearFilters(): void {
    this.filterMarksValues$.next(new Set<string>());
    this.filterTeamsValues$.next(new Set<string>());
  }

  public clearSearchValue(): void {
    this.searchValue$.next('');
  }

  public expandMark(markId: string): void {
    this.actions$.next((storage: RichMarkWithTasksModel[]) => {
      return storage.map(mark => {
        if (mark.stageMarkId === markId) {
          mark.isExpanded = !mark.isExpanded;
        }
        return mark;
      });
    });
  }

  public updateMarkTeams(markId: string, teamIds: string[]): void {
    this.store.selectOnce(TeamsState).subscribe((storageTeams: TeamShortModel[]) => {
      const teams: TeamShortModel[] = teamIds.map((teamId: string) =>
        storageTeams.find((storageTeam: TeamShortModel) => storageTeam.id === teamId)
      );
      this.actions$.next((storage: RichMarkWithTasksModel[]) => {
        return storage.map(mark => {
          if (mark.stageMarkId === markId) {
            mark.teams = teams;
            mark.displayTeams = WorkingGroupDataService.getFormattedString(teams.map(markTeam => markTeam.name));
          }
          return mark;
        });
      });
    });
  }

  public updateMark(markId: string, targetMark: Partial<RichMarkWithTasksModel>): void {
    this.actions$.next((storage: RichMarkWithTasksModel[]) => {
      return storage.map(mark => {
        if (mark.stageMarkId === markId) {
          mark = { ...mark, ...targetMark };
        }
        return mark;
      });
    });
  }

  public updateTaskStatus(taskId: string, status: TaskStatus): void {
    this.actions$.next((storage: RichMarkWithTasksModel[]) => {
      return storage.map((mark: RichMarkWithTasksModel) => {
        if (isNonEmptyArray(mark.richTasks)) {
          const markWithUpdatedTasks: RichTaskModel[] = mark.richTasks.map((task: RichTaskModel) => {
            if (task.id === taskId) {
              return { ...task, status };
            }
            return task;
          });
          mark = { ...mark, richTasks: markWithUpdatedTasks };
        }
        return mark;
      });
    });
  }

  public updateStageMarkStatus(stageMarkId: string, status: StageMarkStatus): void {
    this.actions$.next((storage: RichMarkWithTasksModel[]) => {
      return storage.map((stageMark: RichMarkWithTasksModel) => {
        if (stageMark.stageMarkId === stageMarkId) {
          stageMark = { ...stageMark, stageMarkStatus: status };
        }
        return stageMark;
      });
    });
  }

  public removeMark(markId: string): void {
    this.stagesTreeStorageService.deleteStageMarkFromStage();
    this.actions$.next((storage: RichMarkWithTasksModel[]) => {
      return storage.filter(mark => mark.stageMarkId !== markId);
    });
  }

  public restoreMark(mark: RichMarkWithTasksModel, index: number): void {
    this.stagesTreeStorageService.addStageMarksToStage();
    this.actions$.next((storage: RichMarkWithTasksModel[]) => {
      storage.splice(index, 0, mark);
      return storage;
    });
  }

  private getRichMarkWithTasksModel(mark: MarkWithTasksModel, users: UserShortModel[]): RichMarkWithTasksModel {
    const teamsNames: string[] = mark.teams.map(team => team.name);
    const tasks: RichTaskModel[] = mark.tasks.map(task => {
      const filteredUsers: UserShortModel[] = users.filter(user => task.userIds.includes(user.id));
      const usersDisplayNames: string[] = filteredUsers.map(user => getUserTextRepresentation(user));
      return {
        ...task,
        displayUsers: WorkingGroupDataService.getFormattedString(usersDisplayNames),
        users: filteredUsers
      };
    });

    return {
      ...mark,
      displayTeams: WorkingGroupDataService.getFormattedString(teamsNames),
      tasks: undefined,
      richTasks: tasks,
      isExpanded: false
    };
  }

  private static filterData(
    args: [RichMarkWithTasksModel[], string, Set<string>, Set<string>]
  ): RichMarkWithTasksModel[] {
    const [originalMarks, searchValue, filterMarksValues, filterTeamsValues]: [
      RichMarkWithTasksModel[],
      string,
      Set<string>,
      Set<string>
    ] = args;
    const marks: RichMarkWithTasksModel[] = originalMarks.map((mark: RichMarkWithTasksModel) => ({ ...mark }));

    const filterNameIsEmpty: boolean = filterMarksValues.size === 0;
    const filterPerformerIsEmpty: boolean = filterTeamsValues.size === 0;

    const filteredMarks: () => RichMarkWithTasksModel[] = (): RichMarkWithTasksModel[] =>
      marks.filter((mark: RichMarkWithTasksModel) => {
        const hasTeams: boolean =
          filterPerformerIsEmpty || !isNullOrUndefined(mark.teams.find(team => filterTeamsValues.has(team.id)));
        const hasName: boolean = filterNameIsEmpty || filterMarksValues.has(mark.stageMarkId);

        return hasName && hasTeams;
      });

    const filtersNotSet: boolean = filterNameIsEmpty && filterPerformerIsEmpty;

    const filteredRows: RichMarkWithTasksModel[] = filtersNotSet ? marks : filteredMarks();

    const searchRegExp: RegExp = new RegExp(getMultiwordExp(searchValue), 'guim');
    const searchValueIsEmpty: boolean = searchValue === '';

    const foundRows: () => RichMarkWithTasksModel[] = (): RichMarkWithTasksModel[] =>
      filteredRows.filter(mark => {
        const foundTasks: RichTaskModel[] = mark.richTasks.filter(task => {
          const taskFieldsList: string[] = [task.name, task.displayUsers];

          return taskFieldsList.join(' ').match(searchRegExp) !== null;
        });

        const markFieldsList: string[] = [mark.markName, mark.displayTeams];
        const markHasSubstring: boolean = searchValueIsEmpty || markFieldsList.join(' ').match(searchRegExp) !== null;

        const tasksHasSubstring: boolean = foundTasks.length > 0;

        if (!markHasSubstring && !tasksHasSubstring) {
          return false;
        }

        if (tasksHasSubstring) {
          mark.richTasks = foundTasks;
          mark.isExpanded = mark.richTasks.length > 0;
        }
        return true;
      });

    return searchValueIsEmpty ? filteredRows : foundRows();
  }

  private static getFormattedString(stringList: string[]): string {
    return stringList.length === 0 ? '-' : stringList.join(',\n');
  }
}
