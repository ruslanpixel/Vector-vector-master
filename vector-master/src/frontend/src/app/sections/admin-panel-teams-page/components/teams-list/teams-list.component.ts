import { ChangeDetectionStrategy, Component, EventEmitter, Input, Output } from '@angular/core';
import { MatDialog, MatDialogRef } from '@angular/material/dialog';
import { TeamShortModel } from '@app/declarations';
import { CreateTeamComponent } from '@app/dialogs';
import { notNil } from '@app/functions/rxjs-operators/not-nil';

@Component({
  selector: 'app-teams-list',
  templateUrl: './teams-list.component.html',
  styleUrls: ['./teams-list.component.scss'],
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class TeamsListComponent {
  @Input() public selected: TeamShortModel | null;
  @Input() public teams: TeamShortModel[];

  @Output() public select: EventEmitter<TeamShortModel> = new EventEmitter<TeamShortModel>();
  @Output() public delete: EventEmitter<TeamShortModel> = new EventEmitter<TeamShortModel>();
  @Output() public create: EventEmitter<TeamShortModel> = new EventEmitter<TeamShortModel>();
  @Output() public update: EventEmitter<TeamShortModel> = new EventEmitter<TeamShortModel>();

  constructor(private readonly dialog: MatDialog) {}

  public selectHandler(team: TeamShortModel): void {
    this.selected = team;
    this.select.emit(this.selected);
  }

  public createHandler(team: TeamShortModel): void {
    this.create.emit(team);
  }

  public openCreateDialog(): void {
    const dialog: MatDialogRef<CreateTeamComponent, any> = this.dialog.open(CreateTeamComponent);
    dialog
      .afterClosed()
      .pipe(notNil())
      .subscribe((result: TeamShortModel) => this.createHandler(result));
  }

  public openUpdateDialog(data: TeamShortModel): void {
    const dialog: MatDialogRef<CreateTeamComponent, any> = this.dialog.open(CreateTeamComponent, { data });
    dialog
      .afterClosed()
      .pipe(notNil())
      .subscribe((result: TeamShortModel) => this.update.emit(result));
  }
}
