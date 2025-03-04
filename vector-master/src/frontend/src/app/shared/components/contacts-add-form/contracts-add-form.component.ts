import { Component, EventEmitter, Input, Output } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { ContactModel } from '@app/declarations/models/contact.model';
import { phoneValidator } from '@app/functions/validators/phone.validator';
import { isNil } from 'lodash';

@Component({
  selector: 'app-contacts-add-form',
  templateUrl: './contracts-add-form.component.html',
  styleUrls: ['./contracts-add-form.component.scss']
})
export class ContactsSelectorTooltipComponent {
  public isEditing: boolean = false;
  public form: FormGroup;

  @Input()
  public set contact(value: ContactModel) {
    if (!isNil(value)) {
      this.form.patchValue(value);
      this.isEditing = true;
    }
  }

  @Output()
  public save: EventEmitter<ContactModel> = new EventEmitter();

  @Output()
  public cancel: EventEmitter<void> = new EventEmitter();

  constructor(private readonly formBuilder: FormBuilder) {
    this.form = this.formBuilder.group({
      fullName: [null, Validators.required],
      position: [null, Validators.minLength(1)],
      workPhone: [null, phoneValidator],
      mobilePhone: [null, phoneValidator],
      email: [null, Validators.email]
    });
  }
}
