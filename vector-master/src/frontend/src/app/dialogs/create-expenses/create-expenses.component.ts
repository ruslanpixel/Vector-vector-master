import { Component, Inject } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { MAT_DIALOG_DATA, MatDialogRef } from '@angular/material/dialog';
import { DocumentInfoModel, ExpenseModel } from '@app/declarations';
import { uploaderAlternativeValidator } from '@app/functions/validators';
import { trimmedStringLengthValidator } from '@app/functions/validators/trimmed-string-length.validator';

import { DialogWithDocumentUploader } from '../dialog-with-document-uploader.class';

export interface ExpenseDialogModel {
  projectDocuments: DocumentInfoModel[];
  expense?: ExpenseModel;
}

@Component({
  selector: 'app-create-expenses',
  templateUrl: './create-expenses.component.html',
  styleUrls: ['./create-expenses.component.scss']
})
export class CreateExpensesComponent extends DialogWithDocumentUploader {
  public get isEditing(): boolean {
    return this.data.expense.id !== null;
  }

  public form: FormGroup;
  public static defaultExpenseModel: ExpenseModel = {
    id: null,
    documents: [],
    name: null,
    amount: null,
    counterparty: null
  };

  constructor(
    private readonly _fb: FormBuilder,
    @Inject(MAT_DIALOG_DATA) public data: ExpenseDialogModel,
    private readonly dialogReference: MatDialogRef<CreateExpensesComponent>
  ) {
    super();

    if (this.data.expense === null) {
      this.data.expense = CreateExpensesComponent.defaultExpenseModel;
    }

    this.form = this._fb.group(
      {
        name: [this.data.expense.name, [Validators.required, trimmedStringLengthValidator()]],

        amount: [this.data.expense.amount, [Validators.required, Validators.min(0)]],

        counterparty: [this.data.expense.counterparty, Validators.required],

        documentsAttacher: [this.data.expense.documents],

        documentsUploader: [[]]
      },
      { validator: uploaderAlternativeValidator() }
    );
  }

  public closeWithData(): void {
    this.dialogReference.close({
      id: this.data.expense.id,
      name: this.form.get('name').value,
      amount: this.form.get('amount').value,
      counterparty: this.form.get('counterparty').value,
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
