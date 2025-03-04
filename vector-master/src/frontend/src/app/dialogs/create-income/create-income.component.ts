import { Component, Inject } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { MAT_DIALOG_DATA, MatDialogRef } from '@angular/material/dialog';
import { DocumentInfoModel, IncomeModel } from '@app/declarations';
import { isNullOrUndefined } from '@app/functions/is-null-or-undefined.function';
import { uploaderAlternativeValidator } from '@app/functions/validators';
import { trimmedStringLengthValidator } from '@app/functions/validators/trimmed-string-length.validator';
import { startOfToday } from 'date-fns';

import { DialogWithDocumentUploader } from '../dialog-with-document-uploader.class';

export interface IncomeDialogModel {
  projectDocuments: DocumentInfoModel[];
  income?: IncomeModel;
}

@Component({
  selector: 'app-create-income',
  templateUrl: './create-income.component.html',
  styleUrls: ['./create-income.component.scss']
})
export class CreateIncomeComponent extends DialogWithDocumentUploader {
  public get isEditing(): boolean {
    return this.data.income.id !== null;
  }

  public form: FormGroup;
  public static defaultIncomeModel: IncomeModel = {
    id: null,
    documents: [],
    name: null,
    amount: null,
    number: null,
    date: startOfToday(),
    prepayment: 0
  };

  constructor(
    @Inject(MAT_DIALOG_DATA) public data: IncomeDialogModel,
    private readonly formBuilder: FormBuilder,
    private readonly dialogReference: MatDialogRef<CreateIncomeComponent>
  ) {
    super();

    if (isNullOrUndefined(this.data.income)) {
      this.data.income = CreateIncomeComponent.defaultIncomeModel;
    }

    this.form = this.formBuilder.group(
      {
        name: [this.data.income.name, [Validators.required, trimmedStringLengthValidator()]],

        amount: [this.data.income.amount, [Validators.required, Validators.min(0)]],

        documentsAttacher: [this.data.income.documents],

        documentsUploader: [[]],

        number: [this.data.income.number, [Validators.required, trimmedStringLengthValidator()]],

        date: [this.data.income.date, Validators.required],

        prepayment: [this.data.income.prepayment, Validators.min(0)]
      },
      { validators: uploaderAlternativeValidator() }
    );
  }

  public closeWithData(): void {
    this.dialogReference.close({
      ...this.form.value,
      id: this.data.income.id,
      prepayment: !isNullOrUndefined(this.form.get('prepayment').value) ? this.form.get('prepayment').value : 0,
      documents: [
        ...(this.form.get('documentsUploader').value as DocumentInfoModel[]),
        ...(this.form.get('documentsAttacher').value as DocumentInfoModel[])
      ]
    });
  }

  public closeWithoutSaving(): void {
    this.dialogReference.close(null);
  }
}
