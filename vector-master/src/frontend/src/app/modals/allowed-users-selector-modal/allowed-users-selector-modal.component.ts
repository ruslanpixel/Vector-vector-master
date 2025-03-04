import { ChangeDetectionStrategy, Component, Inject, ViewEncapsulation } from '@angular/core';
import { FormControl } from '@angular/forms';
import { MODAL_DATA_TOKEN } from '@app/constants';
import {
  AllowedUsersSelectorModalData,
  PermissionAccess,
  PermissionName,
  PermissionType,
  UserShortModel
} from '@app/declarations';
import { ModalRef } from '@app/declarations/classes/common';
import { stringFilterPredicate } from '@app/functions';
import { UsersState } from '@app/stores';
import { Store } from '@ngxs/store';
import { BehaviorSubject, combineLatest, Observable } from 'rxjs';
import { map, shareReplay, take } from 'rxjs/operators';

@Component({
  selector: 'app-allowed-users-selector-modal',
  templateUrl: './allowed-users-selector-modal.component.html',
  styleUrls: ['./allowed-users-selector-modal.component.scss'],
  encapsulation: ViewEncapsulation.Emulated,
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class AllowedUsersSelectorModalComponent {
  private readonly requiredPermissionAccess: PermissionAccess = {
    name: PermissionName.Projects,
    type: PermissionType.ReadOnlyMine
  };

  private readonly allowedUserIds$: BehaviorSubject<string[]> = new BehaviorSubject([]);

  public unallowedUserIdsControl: FormControl = new FormControl([]);
  public allowedUserIdsControl: FormControl = new FormControl([]);

  private readonly users$: Observable<UserShortModel[]> = this.store
    .select(UsersState.getByPermissions([this.requiredPermissionAccess]))
    .pipe(shareReplay(1));

  private readonly unallowedUsers$: Observable<UserShortModel[]> = combineLatest([
    this.users$,
    this.allowedUserIds$
  ]).pipe(
    map(([users, allowedUserIds]: [UserShortModel[], string[]]) =>
      users.filter((user: UserShortModel) => !allowedUserIds.includes(user.id))
    )
  );
  private readonly unallowedUsersFilterValue$: BehaviorSubject<string> = new BehaviorSubject('');

  public readonly filteredUnallowedUsers$: Observable<UserShortModel[]> = combineLatest([
    this.unallowedUsers$,
    this.unallowedUsersFilterValue$
  ]).pipe(
    map(([users, filterValue]: [UserShortModel[], string]) =>
      users.filter((user: UserShortModel) => AllowedUsersSelectorModalComponent.userFilterPredicate(filterValue, user))
    )
  );

  private readonly allowedUsers$: Observable<UserShortModel[]> = combineLatest([
    this.users$,
    this.allowedUserIds$
  ]).pipe(
    map(([users, allowedUserIds]: [UserShortModel[], string[]]) =>
      users.filter((user: UserShortModel) => allowedUserIds.includes(user.id))
    )
  );
  private readonly allowedUsersFilterValue$: BehaviorSubject<string> = new BehaviorSubject('');
  public readonly filteredAllowedUsers$: Observable<UserShortModel[]> = combineLatest([
    this.allowedUsers$,
    this.allowedUsersFilterValue$
  ]).pipe(
    map(([users, filterValue]: [UserShortModel[], string]) =>
      users.filter((user: UserShortModel) => AllowedUsersSelectorModalComponent.userFilterPredicate(filterValue, user))
    )
  );

  constructor(
    @Inject(MODAL_DATA_TOKEN) public readonly data: AllowedUsersSelectorModalData,
    private readonly modalRef: ModalRef<string[]>,
    private readonly store: Store
  ) {
    this.allowedUserIds$.next(this.data.allowedUserIds);
  }

  public isUnallowedUserSelected(userId: string): void {
    return this.unallowedUserIdsControl.value.includes(userId);
  }

  public isAllowedUserSelected(userId: string): void {
    return this.allowedUserIdsControl.value.includes(userId);
  }

  public close(): void {
    this.modalRef.close(null);
  }

  public cancel(): void {
    this.modalRef.close(null);
  }

  public confirm(): void {
    this.allowedUserIds$.pipe(take(1)).subscribe((allowedUserIds: string[]) => this.modalRef.close(allowedUserIds));
  }

  public setUnallowedFilterValue(filterValue: string): void {
    this.unallowedUsersFilterValue$.next(filterValue);
  }

  public setAllowedFilterValue(filterValue: string): void {
    this.allowedUsersFilterValue$.next(filterValue);
  }

  public addToAllowed(): void {
    this.allowedUserIds$
      .pipe(take(1))
      .subscribe((allowedUserIds: string[]) =>
        this.allowedUserIds$.next([...allowedUserIds, ...this.unallowedUserIdsControl.value])
      );
    this.unallowedUserIdsControl.setValue([]);
  }
  public removeFromAllowed(): void {
    this.allowedUserIds$
      .pipe(take(1))
      .subscribe((allowedUserIds: string[]) =>
        this.allowedUserIds$.next(
          allowedUserIds.filter((allowedId: string) => !this.allowedUserIdsControl.value.includes(allowedId))
        )
      );
    this.allowedUserIdsControl.setValue([]);
  }

  private static userFilterPredicate(filterValue: string, user: UserShortModel): boolean {
    return (
      stringFilterPredicate(filterValue, user.displayName) ||
      stringFilterPredicate(filterValue, user.userName) ||
      stringFilterPredicate(filterValue, user.email)
    );
  }
}
