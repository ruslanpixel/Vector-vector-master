import { ChangeDetectionStrategy, Component, Inject } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { MAT_DIALOG_DATA } from '@angular/material/dialog';
import { ContactModel } from '@app/declarations/models/contact.model';
import { phoneValidator } from '@app/functions/validators/phone.validator';
import { isNil } from 'lodash';

@Component({
  selector: 'app-edit-service-task',
  templateUrl: './add-contact.component.html',
  styleUrls: ['./add-contact.component.scss'],
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class AddContactComponent {
  public readonly form: FormGroup;

  constructor(@Inject(MAT_DIALOG_DATA) private readonly data: ContactModel, private readonly formBuilder: FormBuilder) {
    const initializationData: ContactModel = {
      id: null,
      fullName: null,
      position: null,
      workPhone: null,
      mobilePhone: null,
      email: null,
      ...data
    };

    this.form = this.formBuilder.group({
      fullName: [initializationData.fullName, Validators.required],
      position: [initializationData.position, Validators.minLength(1)],
      workPhone: [initializationData.workPhone, phoneValidator],
      mobilePhone: [initializationData.mobilePhone, phoneValidator],
      email: [initializationData.email, Validators.email]
    });
  }

  public get isEditing(): boolean {
    return !isNil(this.data.id);
  }

  public getResult(): ContactModel {
    return {
      ...this.data,
      ...this.form.value
    };
  }
}
