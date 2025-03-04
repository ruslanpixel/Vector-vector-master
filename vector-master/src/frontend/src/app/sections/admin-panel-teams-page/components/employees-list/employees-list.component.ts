import { ChangeDetectionStrategy, Component, EventEmitter, Inject, Input, Output } from '@angular/core';
import { MatDialog, MatDialogRef } from '@angular/material/dialog';
import { GET_USER_TEXT_REPRESENTATION_TOKEN } from '@app/constants';
import { AuthUserModel, CallableFunctionType, TeamShortModel } from '@app/declarations';
import { AddEmployeesComponent } from '@app/dialogs';
import { isNullOrUndefined } from '@app/functions/is-null-or-undefined.function';
import { TranslatePipe } from '@ngx-translate/core';
import { filter } from 'rxjs/operators';

@Component({
  selector: 'app-employees-list',
  templateUrl: './employees-list.component.html',
  styleUrls: ['./employees-list.component.scss'],
  changeDetection: ChangeDetectionStrategy.OnPush,
  providers: [TranslatePipe]
})
export class EmployeesListComponent {
  @Input() public attachedTeam: TeamShortModel = null;
  @Input() public employees: Partial<AuthUserModel>[] = [];
  @Input() public isLoading: boolean = true;

  @Output() public attachEmployee: EventEmitter<string[]> = new EventEmitter<string[]>();

  public get isNotTeam(): boolean {
    return isNullOrUndefined(this.attachedTeam);
  }

  constructor(
    @Inject(GET_USER_TEXT_REPRESENTATION_TOKEN)
    public getUserTextRepresentation: CallableFunctionType<string>,
    private readonly dialog: MatDialog
  ) {}

  public attachEmployeeHandler(userIds: string[]): void {
    this.attachEmployee.emit(userIds);
  }

  public openAddEmployeeDialog(): void {
    const dialog: MatDialogRef<AddEmployeesComponent, any> = this.dialog.open(AddEmployeesComponent, {
      data: { employees: this.employees }
    });

    dialog
      .afterClosed()
      .pipe(filter(item => !!item))
      .subscribe((employees: Partial<AuthUserModel>[]) => {
        this.attachEmployeeHandler(employees.map(item => item.id));
      });
  }
}
