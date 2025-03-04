import { NgModule } from '@angular/core';
import { SharedModule } from '@app/shared/shared.module';

import {
  AddEmployeesComponent,
  AssignTeamsToStageComponent,
  AttachDocumentComponent,
  CreateExpensesComponent,
  CreateIncomeComponent,
  CreateProjectDialogComponent,
  CreateStageComponent,
  CreateTeamComponent,
  DeleteConfirmComponent,
  EditCalendarSchemeComponent,
  EditCalendarSchemeDayComponent,
  EditServiceTaskComponent
} from '.';
import { AddContactComponent } from './add-contact/add-contact.component';
import { AddTemplateTaskComponent } from './add-template-task/add-template-task.component';
import { CreateFolderComponent } from './create-folder/create-folder.component';
import { EditImageDialogComponent } from './edit-image-dialog/edit-image-dialog.component';
import { LoadFromExcelComponent } from './load-from-excel/load-from-excel.component';
import { NewUploadDocumentComponent } from './new-upload-document/new-upload-document.component';

const DIALOGS: any[] = [
  AddEmployeesComponent,
  AssignTeamsToStageComponent,
  AttachDocumentComponent,
  CreateExpensesComponent,
  CreateIncomeComponent,
  CreateStageComponent,
  CreateTeamComponent,
  DeleteConfirmComponent,
  EditCalendarSchemeComponent,
  EditCalendarSchemeDayComponent,
  EditServiceTaskComponent,
  NewUploadDocumentComponent,
  CreateProjectDialogComponent,
  EditImageDialogComponent,
  CreateFolderComponent,
  AddContactComponent,
  AddTemplateTaskComponent,
  LoadFromExcelComponent
];

@NgModule({
  declarations: DIALOGS,
  imports: [SharedModule],
  exports: DIALOGS,
  entryComponents: DIALOGS
})
/** @deprecated */
export class DialogsModule {}
