import { Injectable } from '@angular/core';
import { MarkDetailModel, PermissionName, PermissionType } from '@app/declarations';
import { getPermissionString } from '@app/functions';
import { isNullOrUndefined } from '@app/functions/is-null-or-undefined.function';
import { MarksRequestsService } from '@app/services/requests/marks-requests.service';
import { CurrentMarkState, CurrentUserState } from '@app/stores';
import { Store } from '@ngxs/store';
import { combineLatest, Observable, of, Subject } from 'rxjs';
import { debounceTime, first, map, shareReplay, switchMap } from 'rxjs/operators';

export interface UpdateTemplateTasksCountAction {
  markId: string;
  templateTasksCount: number;
}

@Injectable()
export class SelectedMarkService {
  public readonly selectedItemId$: Observable<string> = this.store
    .select(CurrentMarkState)
    .pipe(map((mark: MarkDetailModel) => mark.id));

  public readonly updateTemplateTasksCount$: Subject<UpdateTemplateTasksCountAction> = new Subject<
    UpdateTemplateTasksCountAction
  >();

  public readonly canEditChecklists$: Observable<boolean> = combineLatest([
    this.store.select(
      CurrentUserState.hasTargetPermission(getPermissionString(PermissionName.MarkCheckLists, PermissionType.Edit))
    ),
    this.store.select(
      CurrentUserState.hasTargetPermission(
        getPermissionString(PermissionName.MarkCheckLists, PermissionType.EditOnlyMine)
      )
    ),
    this.selectedItemId$
  ]).pipe(
    debounceTime(0),
    switchMap(
      ([hasCheckListEditPermission, hasCheckListEditOnlyMinePermission, selectedItemId]: [
        boolean,
        boolean,
        string
      ]) => {
        if (hasCheckListEditPermission) {
          return of(true);
        }
        if (hasCheckListEditOnlyMinePermission && !isNullOrUndefined(selectedItemId)) {
          return this.marksRequestsService.getEditable(selectedItemId).pipe(map(editable => editable));
        }
        return of(false);
      }
    ),
    shareReplay(1)
  );

  public readonly canEditTemplateTasks$: Observable<boolean> = combineLatest([
    this.store.select(
      CurrentUserState.hasTargetPermission(getPermissionString(PermissionName.MarkTemplateTasks, PermissionType.Edit))
    ),
    this.store.select(
      CurrentUserState.hasTargetPermission(
        getPermissionString(PermissionName.MarkTemplateTasks, PermissionType.EditOnlyMine)
      )
    ),
    this.selectedItemId$
  ]).pipe(
    debounceTime(0),
    switchMap(
      ([hasCheckListEditPermission, hasCheckListEditOnlyMinePermission, selectedItemId]: [
        boolean,
        boolean,
        string
      ]) => {
        if (hasCheckListEditPermission) {
          return of(true);
        }
        if (hasCheckListEditOnlyMinePermission && !isNullOrUndefined(selectedItemId)) {
          return this.marksRequestsService.getEditable(selectedItemId).pipe(map(editable => editable));
        }
        return of(false);
      }
    ),
    shareReplay(1)
  );

  constructor(private readonly marksRequestsService: MarksRequestsService, private readonly store: Store) {}

  public updateTemplateTasksCount(templateTasksCount: number): void {
    this.selectedItemId$.pipe(first()).subscribe(selectedItemId => {
      this.updateTemplateTasksCount$.next({
        markId: selectedItemId,
        templateTasksCount
      });
    });
  }
}
