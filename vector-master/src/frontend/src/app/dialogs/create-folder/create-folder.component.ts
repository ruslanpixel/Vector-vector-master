import { Component, Inject } from '@angular/core';
import { AbstractControl, FormControl, ValidationErrors, Validators } from '@angular/forms';
import { MAT_DIALOG_DATA, MatDialogRef } from '@angular/material/dialog';
import { FolderModel } from '@app/declarations';
import { trimmedStringLengthValidator } from '@app/functions/validators';
import { get, isNil } from 'lodash';

@Component({
  selector: 'app-create-folder',
  templateUrl: './create-folder.component.html',
  styleUrls: ['./create-folder.component.scss']
})
export class CreateFolderComponent {
  public readonly control: FormControl;

  public get isCreating(): boolean {
    return isNil(this.folder);
  }

  constructor(
    private readonly dialogReference: MatDialogRef<CreateFolderComponent>,
    @Inject(MAT_DIALOG_DATA) private readonly folder: FolderModel
  ) {
    const value: any = get(this.folder, 'name', null);
    const validators: ((control: AbstractControl) => ValidationErrors)[] = [
      Validators.required,
      trimmedStringLengthValidator()
    ];

    this.control = new FormControl(value, validators);
  }

  public closeWithSaving(): void {
    this.dialogReference.close({
      ...this.folder,
      name: this.control.value
    });
  }
}
