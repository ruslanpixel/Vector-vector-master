import { Component, Inject } from '@angular/core';
import { FormControl, FormGroup, Validators } from '@angular/forms';
import { MAT_DIALOG_DATA, MatDialogRef } from '@angular/material/dialog';
import { TeamShortModel } from '@app/declarations/models/team-short.model';
import { trimmedStringLengthValidator } from '@app/functions/validators';

@Component({
  selector: 'app-create-team',
  templateUrl: './create-team.component.html',
  styleUrls: ['./create-team.component.scss']
})
export class CreateTeamComponent {
  public get isEditing(): boolean {
    return this.team.id !== null;
  }

  public form: FormGroup;
  public static defaultTeam: TeamShortModel = {
    id: null,
    name: null,
    usersCount: 0
  };

  constructor(
    @Inject(MAT_DIALOG_DATA)
    private readonly team: TeamShortModel,
    private readonly dialogReference: MatDialogRef<CreateTeamComponent>
  ) {
    if (team === null) {
      this.team = CreateTeamComponent.defaultTeam;
    }

    this.form = new FormGroup({
      name: new FormControl(this.team.name, [Validators.required, trimmedStringLengthValidator()])
    });
  }

  public submitForm(): void {
    this.dialogReference.close({ ...this.team, ...this.form.value });
  }
}
