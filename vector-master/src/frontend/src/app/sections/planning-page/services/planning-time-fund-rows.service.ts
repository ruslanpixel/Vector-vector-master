import { Injectable } from '@angular/core';
import {
  Duration,
  PlanningServiceTaskModel,
  PlanningTimeFundRowData,
  PlanningTimeFundRowType,
  PlanningTimeFundTeamWithServiceTasks,
  PlanningTimeFundUserWithServiceTasks,
  PlanningTimeFundWithServiceTasks,
  UserShortModel
} from '@app/declarations';
import { getUserTextRepresentation, stringFilterPredicate } from '@app/functions';
import { CalendarService, SelectedTimePeriodService } from '@app/services';
import { PlanningTimeFundState, UsersState } from '@app/stores';
import { Store } from '@ngxs/store';
import { BehaviorSubject, combineLatest, Observable } from 'rxjs';
import { map, shareReplay, switchMap, take } from 'rxjs/operators';

interface UsersSearchParams {
  filterValueIsEmpty: boolean;
  foundUserIds: string[];
}

@Injectable()
export class PlanningTimeFundRowsService {
  private readonly filterValue$: BehaviorSubject<string> = new BehaviorSubject('');
  private readonly users$: Observable<UserShortModel[]> = this.store.select(UsersState);

  private readonly usersSearchParams$: Observable<UsersSearchParams> = combineLatest([
    this.filterValue$,
    this.users$
  ]).pipe(
    map(([filterValue, users]: [string, UserShortModel[]]) => {
      const foundUserIds: string[] = users.reduce((ids: string[], user: UserShortModel) => {
        if (stringFilterPredicate(filterValue, getUserTextRepresentation(user))) {
          ids.push(user.id);
        }
        return ids;
      }, []);
      return {
        filterValueIsEmpty: filterValue === '',
        foundUserIds
      };
    })
  );

  private readonly timeFund$: Observable<PlanningTimeFundWithServiceTasks> = this.store.select(
    PlanningTimeFundState.timeFundWithServiceTasks()
  );

  public readonly durationWorkingMinutes$: Observable<number> = this.selectedTimePeriodService.timePeriod$.pipe(
    switchMap((duration: Duration) => this.calendarService.getWorkingHoursForDuration(duration)),
    map((durationWorkingHours: number) => durationWorkingHours * 60),
    shareReplay(1)
  );

  public readonly expandedRows$: BehaviorSubject<Set<string>> = new BehaviorSubject(new Set());

  public readonly timeFundRowsMap$: Observable<Map<string, PlanningTimeFundRowData>> = combineLatest([
    this.timeFund$,
    this.expandedRows$,
    this.usersSearchParams$
  ]).pipe(
    map(
      ([timeFund, expandedRows, usersSearchParams]: [
        PlanningTimeFundWithServiceTasks,
        Set<string>,
        UsersSearchParams
      ]) => PlanningTimeFundRowsService.convertTeamsToRows(timeFund.teams, expandedRows, usersSearchParams)
    ),
    map((rowsTree: PlanningTimeFundRowData[]) => PlanningTimeFundRowsService.rowsToPlaneRows(rowsTree)),
    map((rows: PlanningTimeFundRowData[]) =>
      rows.reduce((rowsMap: Map<string, PlanningTimeFundRowData>, row: PlanningTimeFundRowData) => {
        rowsMap.set(row.id, row);
        return rowsMap;
      }, new Map())
    ),
    shareReplay(1)
  );

  constructor(
    private readonly store: Store,
    private readonly calendarService: CalendarService,
    private readonly selectedTimePeriodService: SelectedTimePeriodService
  ) {
    this.timeFundRowsMap$.pipe(take(1)).subscribe((timeFundRowsMap: Map<string, PlanningTimeFundRowData>) => {
      const firstTeamRowId: string = Array.from(timeFundRowsMap.keys())[0];
      this.expandedRows$.next(new Set([firstTeamRowId]));
    });
  }

  public toggleRowExpansion(rowId: string): void {
    this.expandedRows$.pipe(take(1)).subscribe((expandedRows: Set<string>) => {
      if (!expandedRows.has(rowId)) {
        expandedRows.add(rowId);
        this.expandedRows$.next(expandedRows);
        return;
      }
      expandedRows.delete(rowId);
      this.expandedRows$.next(expandedRows);
    });
  }

  public setFilterValue(filterValue: string): void {
    this.filterValue$.next(filterValue);
  }

  private static convertTeamsToRows(
    teams: PlanningTimeFundTeamWithServiceTasks[],
    expandedRows: Set<string>,
    usersSearchParams: UsersSearchParams
  ): PlanningTimeFundRowData[] {
    return teams.reduce(
      (result: PlanningTimeFundRowData[], team: PlanningTimeFundTeamWithServiceTasks, index: number) => {
        const rowId: string = team.teamId;
        const row: PlanningTimeFundRowData = {
          id: rowId,
          data: team,
          type: PlanningTimeFundRowType.Team,
          innerIndex: index,
          children: [],
          parent: null,
          expanded: expandedRows.has(rowId)
        };

        if (expandedRows.has(rowId) || !usersSearchParams.filterValueIsEmpty) {
          const children: PlanningTimeFundRowData[] = PlanningTimeFundRowsService.convertUsersToRows(
            team.teamId,
            team.users,
            row,
            expandedRows,
            usersSearchParams
          );
          row.children = children;
        }

        if (usersSearchParams.filterValueIsEmpty || row.children.length > 0) {
          result.push(row);
        }

        return result;
      },
      []
    );
  }

  private static convertUsersToRows(
    teamId: string,
    users: PlanningTimeFundUserWithServiceTasks[],
    parent: PlanningTimeFundRowData,
    expandedRows: Set<string>,
    usersSearchParams: UsersSearchParams
  ): PlanningTimeFundRowData[] {
    return users.reduce(
      (result: PlanningTimeFundRowData[], user: PlanningTimeFundUserWithServiceTasks, index: number) => {
        const satisfiesTheFilter: boolean = usersSearchParams.foundUserIds.includes(user.userId);
        if (!usersSearchParams.filterValueIsEmpty && !satisfiesTheFilter) {
          return result;
        }

        const rowId: string = `${teamId} ${user.userId}`;
        const row: PlanningTimeFundRowData = {
          id: rowId,
          data: user,
          type: PlanningTimeFundRowType.User,
          innerIndex: index,
          children: [],
          parent,
          expanded: expandedRows.has(rowId)
        };

        if (expandedRows.has(rowId)) {
          const children: PlanningTimeFundRowData[] = PlanningTimeFundRowsService.convertServiceTasksToRows(
            teamId,
            user.userId,
            user.serviceTasks,
            row
          );
          row.children = children;
        }
        result.push(row);
        return result;
      },
      []
    );
  }

  private static convertServiceTasksToRows(
    teamId: string,
    userId: string,
    serviceTasks: PlanningServiceTaskModel[],
    parent: PlanningTimeFundRowData
  ): PlanningTimeFundRowData[] {
    return serviceTasks.map((serviceTask: PlanningServiceTaskModel, index: number) => {
      return {
        id: `${teamId} ${userId} ${serviceTask.serviceTaskId}`,
        data: serviceTask,
        type: PlanningTimeFundRowType.ServiceTask,
        innerIndex: index,
        children: [],
        parent,
        expanded: false
      };
    });
  }

  private static rowsToPlaneRows(rows: PlanningTimeFundRowData[]): PlanningTimeFundRowData[] {
    const planeRows: PlanningTimeFundRowData[] = [];
    for (const row of rows) {
      planeRows.push(row);
      planeRows.push(...PlanningTimeFundRowsService.rowsToPlaneRows(row.children));
    }
    return planeRows;
  }
}
