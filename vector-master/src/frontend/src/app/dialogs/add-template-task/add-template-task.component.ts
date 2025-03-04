import { Component, Inject } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { MAT_DIALOG_DATA } from '@angular/material/dialog';
import { ContactModel } from '@app/declarations/models/contact.model';
import { TemplateTask } from '@app/declarations/models/template-task.model';
import { isNil } from 'lodash';

@Component({
  selector: 'app-add-template-task',
  templateUrl: './add-template-task.component.html',
  styleUrls: ['./add-template-task.component.scss']
})
export class AddTemplateTaskComponent {
  public readonly form: FormGroup;

  constructor(@Inject(MAT_DIALOG_DATA) private readonly data: TemplateTask, private readonly formBuilder: FormBuilder) {
    const initializationData: TemplateTask = {
      name: null,
      completionPercentage: null,
      manHours: null,
      ...data
    };

    this.form = this.formBuilder.group({
      name: [initializationData.name, Validators.required],
      completionPercentage: [initializationData.completionPercentage, [Validators.required, Validators.min(0)]],
      manHours: [initializationData.manHours, [Validators.required, , Validators.min(0)]]
    });
  }

  public get isEditing(): boolean {
    return !isNil(this.data);
  }

  public getResult(): ContactModel {
    return {
      ...this.data,
      ...this.form.value
    };
  }
}
