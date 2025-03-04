import { ChangeDetectionStrategy, Component, Inject, OnDestroy, OnInit } from '@angular/core';
import { FormControl } from '@angular/forms';
import { MAT_DIALOG_DATA } from '@angular/material/dialog';
import { MatSelectionListChange } from '@angular/material/list';
import { GET_USER_TEXT_REPRESENTATION_TOKEN } from '@app/constants';
import { CallableFunctionType, EmployeesListItemInterface, UserShortModel } from '@app/declarations';
import { stringFilterPredicate } from '@app/functions/string-filter-predicate.function';
import { UsersState } from '@app/stores';
import { Store } from '@ngxs/store';
import { combineLatest, Observable, Subject } from 'rxjs';
import { map, startWith, take, takeUntil } from 'rxjs/operators';

@Component({
  selector: 'app-add-employees',
  templateUrl: './add-employees.component.html',
  styleUrls: ['./add-employees.component.scss'],
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class AddEmployeesComponent implements OnInit, OnDestroy {
  public employees$: Observable<EmployeesListItemInterface[]>;
  public filterInput: FormControl = new FormControl();

  public selectedEmployeeIds: Set<string>;

  private readonly unsubscribe$: Subject<void> = new Subject<void>();
  private readonly users$: Observable<UserShortModel[]> = this.store.select(UsersState);

  constructor(
    @Inject(GET_USER_TEXT_REPRESENTATION_TOKEN)
    public getUserTextRepresentation: CallableFunctionType<string>,
    @Inject(MAT_DIALOG_DATA)
    public data: { employees: Partial<UserShortModel>[] },
    private readonly store: Store
  ) {}

  public ngOnInit(): void {
    const selectedEmploeeIds: string[] = this.data.employees.map(
      (selectedEmploee: UserShortModel) => selectedEmploee.id
    );
    this.selectedEmployeeIds = new Set<string>(selectedEmploeeIds);

    this.employees$ = combineLatest([this.users$, this.filterInput.valueChanges.pipe(startWith(''))]).pipe(
      takeUntil(this.unsubscribe$),
      map(([users, filterValue]: [UserShortModel[], string]) => {
        users = users.filter(user => {
          return stringFilterPredicate(filterValue, this.getUserTextRepresentation(user)) && user.roles.length > 0;
        });
        return users.map(user => {
          return {
            selected: this.selectedEmployeeIds.has(user.id),
            employee: user
          };
        });
      })
    );
  }

  public selectionChangeHandler(data: MatSelectionListChange): void {
    const user: UserShortModel = data.option.value;
    if (data.option.selected) {
      this.selectedEmployeeIds.add(user.id);
    } else {
      this.selectedEmployeeIds.delete(user.id);
    }
  }

  public getSelectedEmployeesArray(): Observable<UserShortModel[]> {
    return this.users$
      .pipe(take(1))
      .pipe(
        map((users: UserShortModel[]) => users.filter((user: UserShortModel) => this.selectedEmployeeIds.has(user.id)))
      );
  }

  public ngOnDestroy(): void {
    this.unsubscribe$.next();
    this.unsubscribe$.complete();
  }
}
