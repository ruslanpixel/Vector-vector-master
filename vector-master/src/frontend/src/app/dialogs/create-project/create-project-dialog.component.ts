import { AsyncPipe } from '@angular/common';
import { ChangeDetectionStrategy, Component, Inject, OnDestroy } from '@angular/core';
import { AbstractControl, FormBuilder, FormGroup, ValidationErrors, ValidatorFn, Validators } from '@angular/forms';
import { MAT_DIALOG_DATA, MatDialogRef } from '@angular/material/dialog';
import { TITLE_MAX_LENGTH } from '@app/constants/title-max-length.const';
import { AllowedUsersSelectorModalData, DocumentInfoModel, ProjectModel } from '@app/declarations';
import { ModalsService } from '@app/features/modal/services/modals.service';
import { dateClearTime, distinctUntilSerializedChanged, filterNotNil } from '@app/functions';
import { isNullOrUndefined } from '@app/functions/is-null-or-undefined.function';
import { dateRangeValidator, uploaderAlternativeValidator } from '@app/functions/validators';
import { trimmedStringLengthValidator } from '@app/functions/validators/trimmed-string-length.validator';
import { AllowedUsersSelectorModalComponent } from '@app/modals/allowed-users-selector-modal';
import { isNil } from 'lodash';
import { Observable, Subject, Subscription } from 'rxjs';

import { DialogWithDocumentUploader } from '../dialog-with-document-uploader.class';

export interface CreateProjectDialogModel {
  project: Partial<ProjectModel>;
  documents?: DocumentInfoModel[];
}

const SHORT_NAME_LENGTH: number = 64;

@Component({
  selector: 'app-create-project',
  templateUrl: './create-project-dialog.component.html',
  styleUrls: ['./create-project-dialog.component.scss'],
  changeDetection: ChangeDetectionStrategy.OnPush,
  providers: [AsyncPipe]
})
export class CreateProjectDialogComponent extends DialogWithDocumentUploader implements OnDestroy {
  public get isEditing(): boolean {
    return !isNullOrUndefined(this.data.project.id);
  }

  public form: FormGroup;
  public allDocumentsUploaded: boolean = true;

  private readonly unsubscribe$: Subject<void> = new Subject<void>();

  private readonly subscription: Subscription = new Subscription();

  private static readonly defaultProject: Partial<ProjectModel> = {
    allowedUserIds: [],
    currency: '₽'
  };

  constructor(
    @Inject(MAT_DIALOG_DATA) public readonly data: CreateProjectDialogModel,
    private readonly formBuilder: FormBuilder,
    private readonly dialogRef: MatDialogRef<CreateProjectDialogComponent>,
    private readonly modalsService: ModalsService
  ) {
    super();

    if (isNullOrUndefined(this.data)) {
      this.data = { project: CreateProjectDialogComponent.defaultProject };
    }

    const validatorsForDocumentUploader: ((control: AbstractControl) => ValidationErrors)[] = this.isEditing
      ? []
      : [Validators.required];
    const validatorsForDocuments: ValidatorFn[] = !this.isEditing ? [] : [uploaderAlternativeValidator()];
    this.form = this.formBuilder.group(
      {
        name: [this.data.project.name, [Validators.required, trimmedStringLengthValidator(1, TITLE_MAX_LENGTH)]],
        code: [this.data.project.code, [Validators.required, trimmedStringLengthValidator(1, TITLE_MAX_LENGTH)]],
        shortName: [
          this.data.project.shortName,
          [Validators.required, trimmedStringLengthValidator(1, SHORT_NAME_LENGTH)]
        ],
        income: [this.data.project.income, [Validators.required, Validators.min(1)]],
        currency: [this.data.project.currency, [Validators.required, Validators.maxLength(6)]],
        startDate: [dateClearTime(this.data.project.startDate), Validators.required],
        endDate: [dateClearTime(this.data.project.endDate), Validators.required],
        customer: [this.data.project.customer, Validators.required],
        contractNumber: [this.data.project.contractNumber, [Validators.required, trimmedStringLengthValidator()]],
        contractDate: [this.data.project.contractDate, Validators.required],
        documentsAttacher: [this.data.documents],
        documentsUploader: [[], validatorsForDocumentUploader],
        allowedUserIds: [this.data.project.allowedUserIds, Validators.required],
        projectManagerId: [this.data.project.projectManagerId, Validators.required],
        customerManagerContact: [this.data.project.customerManagerContact],
        customerContacts: [this.data.project.customerContacts]
      },
      { validators: [dateRangeValidator('startDate', 'endDate'), ...validatorsForDocuments] }
    );

    const customerContacts: AbstractControl = this.form.controls.customerContacts;
    const customerManagerContact: AbstractControl = this.form.controls.customerManagerContact;
    this.form.controls.customer.valueChanges.subscribe(value => {
      if (isNil(value)) {
        customerContacts.disable();
        customerManagerContact.disable();
      } else {
        customerContacts.enable();
        customerManagerContact.enable();
      }
    });

    setTimeout(() => {
      const isCreating: boolean = isNil(this.data.project.id);
      if (isCreating) {
        customerContacts.disable();
        customerManagerContact.disable();
      }
    });

    this.subscription.add(this.handleAllowedUserIdsChanges());
  }

  public closeWithoutSaving(): void {
    this.dialogRef.close(null);
  }

  public closeWithData(): void {
    this.dialogRef.close({
      ...this.data.project,
      ...this.form.value,
      attachedFiles: this.form.get('documentsUploader').value,
      detachedFiles: this.isEditing ? this.getDetachedFiles() : []
    });
  }

  public ngOnDestroy(): void {
    this.unsubscribe$.next();
    this.unsubscribe$.complete();
    this.subscription.unsubscribe();
  }

  public openAllowedUsersSelector(): void {
    const allowedUserIdsSelectorResult$: Observable<string[]> = this.modalsService
      .open<AllowedUsersSelectorModalComponent, AllowedUsersSelectorModalData, null>(
        AllowedUsersSelectorModalComponent,
        {
          closeOnBackdropClick: true,
          hasBackdrop: true,
          data: {
            allowedUserIds: this.form.get('allowedUserIds').value
          }
        }
      )
      .pipe(filterNotNil());

    allowedUserIdsSelectorResult$.subscribe((allowedUserIds: string[]) =>
      this.form.get('allowedUserIds').setValue(allowedUserIds)
    );
  }

  private getDetachedFiles(): DocumentInfoModel[] {
    const remainingFiles: DocumentInfoModel[] = this.form.get('documentsAttacher').value as DocumentInfoModel[];
    const remainingFileIds: Set<string> = new Set(remainingFiles.map(file => file.id));
    return this.data.documents.filter(document => !remainingFileIds.has(document.id));
  }

  private handleAllowedUserIdsChanges(): Subscription {
    return this.form
      .get('allowedUserIds')
      .valueChanges.pipe(distinctUntilSerializedChanged())
      .subscribe((allowedUserIds: string) => {
        const currentProjectManagerId: string = this.form.get('projectManagerId').value;
        if (!allowedUserIds.includes(currentProjectManagerId)) {
          this.form.get('projectManagerId').setValue(null);
        }
      });
  }
}
