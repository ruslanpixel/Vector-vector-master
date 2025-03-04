import { AfterViewInit, ChangeDetectionStrategy, Component, OnDestroy, TemplateRef, ViewChild } from '@angular/core';
import { AdminUsersTableRowData, AuthUserModel, RoleModel, UserShortModel } from '@app/declarations';
import { isNullOrUndefined, stringFilterPredicate } from '@app/functions';
import { DataGridTemplateRendererComponent } from '@app/shared/components/data-grid/renderers';
import { RolesState, UsersState } from '@app/stores';
import {
  DatagridColDef,
  DatagridDomLayouts,
  DatagridManipulator,
  DatagridManipulatorConfiguration,
  DatagridThemes
} from '@meistersoft/pupakit';
import { Store } from '@ngxs/store';
import { BehaviorSubject, combineLatest, Observable, Subscription } from 'rxjs';
import { map, shareReplay } from 'rxjs/operators';

const HEADER_HEIGHT: number = 48;
const ROW_HEIGHT: number = 36;

@Component({
  selector: 'app-admin-panel-users-page',
  templateUrl: './admin-panel-users-page.component.html',
  styleUrls: ['./admin-panel-users-page.component.scss'],
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class AdminPanelUsersPageComponent implements AfterViewInit, OnDestroy {
  @ViewChild('rolesCell', { static: false }) public rolesCellRef: TemplateRef<HTMLElement>;

  public readonly datagridManipulator: DatagridManipulator<AdminUsersTableRowData> = new DatagridManipulator(
    new DatagridManipulatorConfiguration({
      theme: DatagridThemes.Default,
      domLayout: DatagridDomLayouts.Normal,
      sizeColumnsToFit: true,
      gridOptions: {
        immutableData: true,
        animateRows: false,
        headerHeight: HEADER_HEIGHT,
        rowBuffer: 0,
        suppressRowClickSelection: true,
        suppressCellSelection: true,
        rowHeight: ROW_HEIGHT
      },
      rowTrackByFn: (row: AdminUsersTableRowData) => row.id
    })
  );

  private readonly filterValue$: BehaviorSubject<string> = new BehaviorSubject('');
  private readonly users$: Observable<UserShortModel[]> = this.store.select(UsersState);
  private readonly filteredUsers$: Observable<UserShortModel[]> = combineLatest([this.users$, this.filterValue$]).pipe(
    map(([users, filterValue]: [UserShortModel[], string]) =>
      users.filter((user: UserShortModel) => AdminPanelUsersPageComponent.filterPredicate(user, filterValue))
    )
  );

  public allRoles$: Observable<RoleModel[]> = this.store.select(RolesState).pipe(shareReplay(1));

  private readonly subscription: Subscription = new Subscription();

  constructor(private readonly store: Store) {}

  public ngAfterViewInit(): void {
    this.setColDefs();
    this.subscription.add(this.handleRowsChanges());
  }

  public ngOnDestroy(): void {
    this.subscription.unsubscribe();
  }

  public setFilterValue(filterValue: string): void {
    this.filterValue$.next(filterValue);
  }

  private handleRowsChanges(): Subscription {
    return this.filteredUsers$.subscribe((users: Partial<AuthUserModel>[]) => {
      const rowsData: AdminUsersTableRowData[] = users.map((user: Partial<AuthUserModel>) => ({
        id: user.id,
        userName: user.userName,
        displayName: user.displayName,
        email: isNullOrUndefined(user.email) ? '-' : user.email,
        roles: user.roles,
        providerName: isNullOrUndefined(user.providerName) ? '-' : user.providerName
      }));
      this.datagridManipulator.setRowData(rowsData);
    });
  }

  private setColDefs(): void {
    const columnDefinitions: DatagridColDef[] = [
      this.generateDefaultColDef('userName', 'Логин', 'userName'),
      this.generateDefaultColDef('email', 'Email', 'email'),
      this.generateDefaultColDef('displayName', 'Имя', 'displayName'),
      this.generateDefaultColDef('email', 'Email', 'email'),
      {
        lockPosition: true,
        colId: 'roles',
        headerName: 'Роли',
        field: 'roles',
        cellRendererFramework: DataGridTemplateRendererComponent,
        cellRendererParams: {
          templateRef: this.rolesCellRef
        },
        isAvailableInSettings: false,
        cellClass: 'users-grid-cell'
      },
      this.generateDefaultColDef('providerName', 'Провайдер', 'providerName')
    ];
    this.datagridManipulator.setColDefs(columnDefinitions);
  }

  private getSortIcons(ionIconName: string): string {
    return `<ion-icon name="${ionIconName}"></ion-icon>`;
  }

  private generateDefaultColDef(colId: string, headerName: string, field: string): DatagridColDef {
    return {
      sortable: true,
      unSortIcon: true,
      lockPosition: true,
      icons: {
        sortUnSort: this.getSortIcons('swap-vertical'),
        sortAscending: this.getSortIcons('caret-up'),
        sortDescending: this.getSortIcons('caret-down')
      },
      colId,
      headerName,
      field,
      isAvailableInSettings: false,
      cellClass: 'users-grid-cell'
    };
  }

  private static filterPredicate(user: UserShortModel, filterValue: string): boolean {
    return stringFilterPredicate(filterValue, user.userName) || stringFilterPredicate(filterValue, user.displayName);
  }
}
