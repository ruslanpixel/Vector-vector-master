import { Component, Inject, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { MAT_DIALOG_DATA, MatDialogRef } from '@angular/material/dialog';
import { ServiceTaskModel } from '@app/declarations';
import { isFakeId } from '@app/functions';
import { isNullOrUndefined } from '@app/functions/is-null-or-undefined.function';
import { trimmedStringLengthValidator } from '@app/functions/validators';

@Component({
  selector: 'app-edit-service-task',
  templateUrl: './edit-service-task.component.html',
  styleUrls: ['./edit-service-task.component.scss']
})
export class EditServiceTaskComponent implements OnInit {
  public serviceTaskForm: FormGroup;

  constructor(
    @Inject(MAT_DIALOG_DATA) public data: ServiceTaskModel,
    private readonly _matDialogRef: MatDialogRef<EditServiceTaskComponent>,
    private readonly _formBuilder: FormBuilder
  ) {}

  public get isEditing(): boolean {
    return !isNullOrUndefined(this.data) && !isFakeId(this.data.id);
  }

  public ngOnInit(): void {
    this._initializeForm();
  }

  public handleData(): Partial<ServiceTaskModel> {
    if (this.serviceTaskForm.invalid) {
      return undefined;
    }
    return {
      ...this.data,
      ...this.serviceTaskForm.value
    };
  }

  public closeDialog(): void {
    this._matDialogRef.close();
  }

  private _initializeForm(): void {
    this.serviceTaskForm = this._formBuilder.group({
      name: [
        this.data !== undefined && this.data.name !== undefined ? this.data.name : '',
        [Validators.required, trimmedStringLengthValidator()]
      ],
      shortName: [
        this.data !== undefined && this.data.shortName !== undefined ? this.data.shortName : '',
        [Validators.required, trimmedStringLengthValidator()]
      ],
      description: [
        this.data !== undefined && this.data.description !== undefined ? this.data.description : '',
        [Validators.required, trimmedStringLengthValidator()]
      ]
    });
  }
}
