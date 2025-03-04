import { DragDropModule } from '@angular/cdk/drag-drop';
import { OverlayModule } from '@angular/cdk/overlay';
import { PortalModule } from '@angular/cdk/portal';
import { CommonModule } from '@angular/common';
import { CUSTOM_ELEMENTS_SCHEMA, NgModule } from '@angular/core';
import { FlexLayoutModule } from '@angular/flex-layout';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { MAT_MOMENT_DATE_FORMATS, MomentDateAdapter } from '@angular/material-moment-adapter';
import { MatAutocompleteModule } from '@angular/material/autocomplete';
import { MatBadgeModule } from '@angular/material/badge';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatCheckboxModule } from '@angular/material/checkbox';
import { MatChipsModule } from '@angular/material/chips';
import { MatNativeDateModule } from '@angular/material/core';
import { MatDatepickerModule } from '@angular/material/datepicker';
import { MatDialogModule } from '@angular/material/dialog';
import { MatDividerModule } from '@angular/material/divider';
import { MatExpansionModule } from '@angular/material/expansion';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatGridListModule } from '@angular/material/grid-list';
import { MatIconModule } from '@angular/material/icon';
import { MatInputModule } from '@angular/material/input';
import { MatListModule } from '@angular/material/list';
import { MatMenuModule } from '@angular/material/menu';
import { MatPaginatorIntl, MatPaginatorModule } from '@angular/material/paginator';
import { MatProgressBarModule } from '@angular/material/progress-bar';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatSelectModule } from '@angular/material/select';
import { MatSidenavModule } from '@angular/material/sidenav';
import { MatSlideToggleModule } from '@angular/material/slide-toggle';
import { MatSnackBarModule } from '@angular/material/snack-bar';
import { MatStepperModule } from '@angular/material/stepper';
import { MatTableModule } from '@angular/material/table';
import { MatTabsModule } from '@angular/material/tabs';
import { MatToolbarModule } from '@angular/material/toolbar';
import { MatTooltipModule } from '@angular/material/tooltip';
import { MatTreeModule } from '@angular/material/tree';
import { RouterModule } from '@angular/router';
import { GET_USER_TEXT_REPRESENTATION_TOKEN, TOAST_MODULE_DEFAULT_CONFIG } from '@app/constants';
import { CustomPaginatorIntl } from '@app/declarations/classes/common';
import { DrawerModule } from '@app/features/drawer/drawer.module';
import { ModalModule } from '@app/features/modal/modal.module';
import { TextEditorComponent } from '@app/features/text-editor/text-editor.component';
import { ToastModule } from '@app/features/toast/toast.module';
import { TreeModule } from '@app/features/tree/tree.module';
import { getUserTextRepresentation } from '@app/functions';
import {
  DocumentAttacherComponent,
  DocumentsUploaderComponent,
  DropAreaComponent,
  EntitySelectorComponent,
  FixedAddButtonComponent,
  LayoutComponent,
  SearchFieldComponent,
  SearchResultHighlighterComponent,
  SkeletonTableComponent,
  UploadsListItemComponent,
  UserPictureComponent
} from '@app/shared/components';
import { EmptyComponent } from '@app/shared/components/empty/empty.component';
import { FileUploaderComponent } from '@app/shared/components/file-uploader/file-uploader.component';
import { LoaderComponent } from '@app/shared/components/loader/loader.component';
import {
  DownloadFileDirective,
  DownloadReportDirective,
  PermissionAccessDirective,
  PermissionGroupAccessDirective,
  TextOverflowDirective
} from '@app/shared/directives';
import {
  BytePipe,
  CheckRolePipe,
  CurrencyFormatPipe,
  EntityFilterPipe,
  FormattedDatePipe,
  FormatTranslationKeyPipe,
  MarkTitleAsyncPipe,
  MinutesToHoursAndMinutesConverterPipe,
  PathDisplayPipe,
  RolesListPipe,
  ServiceTaskAsyncPipe,
  UnsetFieldPlaceholderPipe,
  UserAsyncPipe,
  UserDisplayDataAsyncPipe,
  UserTextRepresentationPipe
} from '@app/shared/pipes';
import { ComponentsModule } from '@meistersoft/pupakit';
import { TranslateModule } from '@ngx-translate/core';
import { AgGridModule } from 'ag-grid-angular';
import { QuillModule } from 'ngx-quill';
import {
  DateAdapter,
  MAT_DATE_FORMATS,
  MAT_DATE_LOCALE,
  SatDatepickerModule,
  SatNativeDateModule
} from 'saturn-datepicker';

import { ChatMessagesComponent } from './components/chat-messages/chat-messages.component';
import { ContactTooltipComponent } from './components/contact-tooltip/contact-tooltip.component';
import { ContactsSelectorTooltipComponent } from './components/contacts-add-form/contracts-add-form.component';
import { ContactsSelectorDropdownComponent } from './components/contacts-selector-dropdown/contacts-selector-dropdown.component';
import { ContactsSelectorComponent } from './components/contacts-selector/contacts-selector.component';
import { CounterPartiesDropdownComponent } from './components/counter-parties-dropdown/counter-parties-dropdown.component';
import { CounterPartiesSelectorComponent } from './components/counter-parties-selector/counter-parties-selector.component';
import { DataGridComponent } from './components/data-grid/data-grid.component';
import { DataGridColumnSettingsComponent } from './components/data-grid/renderers/data-grid-column-settings/data-grid-column-settings.component';
import { DataGridTemplateRendererComponent } from './components/data-grid/renderers/data-grid-template-renderer/data-grid-template-renderer.component';
import { DescriptionComponent } from './components/description/description.component';
import { DocumentInfoRowComponent } from './components/document-info-row/document-info-row.component';
import { DrawerLayoutComponent } from './components/drawer-layout/drawer-layout.component';
import { DurationSelectorComponent } from './components/duration-selector/duration-selector.component';
import { DurationComponent } from './components/duration/duration.component';
import { EntitySelectorUniversalComponent } from './components/entity-selector-universal/entity-selector-universal.component';
import { ExcelDropAreaComponent } from './components/excel-drop-area/excel-drop-area.component';
import { ExcelReportButtonComponent } from './components/excel-report-button/excel-report-button.component';
import { FilterFieldComponent } from './components/filter-field/filter-field.component';
import { FilterSelectorComponent } from './components/filter-selector/filter-selector.component';
import { ImageContainerComponent } from './components/image-container/image-container.component';
import { ImageUploaderComponent } from './components/image-uploader/image-uploader.component';
import { LayoutErrorComponent } from './components/layout-error/layout-error.component';
import { ModalLayoutComponent } from './components/modal-layout/modal-layout.component';
import { StageMarkParametersComponent } from './components/stage-mark-parameters/stage-mark-parameters.component';
import { StageMarkStatusComponent } from './components/stage-mark-status/stage-mark-status.component';
import { TaskStatusOldComponent } from './components/task-status-old/task-status-old.component';
import { TaskStatusComponent } from './components/task-status/task-status.component';
import { TimeIndicatorComponent } from './components/time-indicator/time-indicator.component';
import { TimeSelectorComponent } from './components/time-selector/time-selector.component';
import { TreeSelectorUniversalComponent } from './components/tree-selector-universal/tree-selector-universal.component';
import { UserRolesIndicatorComponent } from './components/user-roles-indicator/user-roles-indicator.component';
import { ClickOutsideDirective } from './directives/click-outside.directive';
import { OpenFileInViewerDirective } from './directives/open-file-in-viewer.directive';
import { TeamAsyncPipe } from './pipes/team-async.pipe';
import { UserRolePresenceAsyncPipe } from './pipes/user-role-presence-async.pipe';

const MAT_MODULES: any[] = [
  MatSlideToggleModule,
  MatAutocompleteModule,
  MatButtonModule,
  MatCardModule,
  MatCheckboxModule,
  MatChipsModule,
  MatDatepickerModule,
  MatDialogModule,
  MatDividerModule,
  MatExpansionModule,
  MatFormFieldModule,
  MatGridListModule,
  MatIconModule,
  MatInputModule,
  MatListModule,
  MatMenuModule,
  MatNativeDateModule,
  MatPaginatorModule,
  MatProgressBarModule,
  MatProgressSpinnerModule,
  MatSelectModule,
  MatSidenavModule,
  MatSnackBarModule,
  MatTableModule,
  MatTabsModule,
  MatToolbarModule,
  MatTooltipModule,
  MatTreeModule,
  MatStepperModule,
  MatBadgeModule,
  DragDropModule
];

const SHARED_MODULES: any[] = [
  CommonModule,
  FlexLayoutModule,
  FormsModule,
  ReactiveFormsModule,
  RouterModule,
  OverlayModule,
  PortalModule,
  SatDatepickerModule,
  SatNativeDateModule,
  MatDatepickerModule,
  DrawerModule,
  ModalModule,
  ToastModule.forRoot(TOAST_MODULE_DEFAULT_CONFIG),
  TreeModule,
  ComponentsModule
];

const SHARED_COMPONENTS: any[] = [
  LayoutComponent,
  DocumentAttacherComponent,
  SearchFieldComponent,
  DocumentsUploaderComponent,
  DropAreaComponent,
  UploadsListItemComponent,
  FixedAddButtonComponent,
  EntitySelectorComponent,
  SkeletonTableComponent,
  CounterPartiesSelectorComponent,
  SearchResultHighlighterComponent,
  LoaderComponent,
  EmptyComponent,
  CounterPartiesDropdownComponent,
  FilterFieldComponent,
  ContactsSelectorComponent,
  ContactsSelectorDropdownComponent,
  ContactsSelectorTooltipComponent,
  ContactTooltipComponent,
  TaskStatusOldComponent,
  ExcelDropAreaComponent,
  TreeSelectorUniversalComponent,
  FilterSelectorComponent,
  UserRolesIndicatorComponent,
  EntitySelectorUniversalComponent,
  ImageUploaderComponent,
  DurationSelectorComponent,
  DescriptionComponent,
  DataGridComponent,
  LayoutComponent,
  UserPictureComponent,
  DurationComponent,
  TaskStatusComponent,
  StageMarkStatusComponent,
  TimeIndicatorComponent,
  TimeSelectorComponent,
  DocumentInfoRowComponent,
  TextEditorComponent,
  FileUploaderComponent,
  DrawerLayoutComponent,
  ImageContainerComponent,
  StageMarkParametersComponent,
  ModalLayoutComponent,
  ChatMessagesComponent,
  LayoutErrorComponent,
  ExcelReportButtonComponent
];

const DATA_GRID_RENDERERS: any[] = [DataGridColumnSettingsComponent, DataGridTemplateRendererComponent];

const SHARED_PIPES: any[] = [
  BytePipe,
  CheckRolePipe,
  RolesListPipe,
  EntityFilterPipe,
  FormattedDatePipe,
  CurrencyFormatPipe,
  PathDisplayPipe,
  MinutesToHoursAndMinutesConverterPipe,
  UnsetFieldPlaceholderPipe,
  UserTextRepresentationPipe,
  UserAsyncPipe,
  UserDisplayDataAsyncPipe,
  UserRolePresenceAsyncPipe,
  TeamAsyncPipe,
  ServiceTaskAsyncPipe,
  FormatTranslationKeyPipe,
  MarkTitleAsyncPipe
];

const SHARED_DIRECTIVES: any[] = [
  DownloadFileDirective,
  TextOverflowDirective,
  ClickOutsideDirective,
  PermissionAccessDirective,
  PermissionGroupAccessDirective,
  TextOverflowDirective,
  OpenFileInViewerDirective,
  DownloadReportDirective
];

@NgModule({
  imports: [
    ...MAT_MODULES,
    ...SHARED_MODULES,
    TranslateModule.forChild(),
    QuillModule.forRoot(),
    AgGridModule.withComponents(...DATA_GRID_RENDERERS)
  ],
  declarations: [...SHARED_DIRECTIVES, ...SHARED_PIPES, ...SHARED_COMPONENTS, ...DATA_GRID_RENDERERS],
  providers: [
    {
      provide: MatPaginatorIntl,
      useClass: CustomPaginatorIntl
    },
    {
      provide: GET_USER_TEXT_REPRESENTATION_TOKEN,
      useValue: getUserTextRepresentation
    },
    {
      provide: DateAdapter,
      useClass: MomentDateAdapter,
      deps: [MAT_DATE_LOCALE]
    },
    {
      provide: MAT_DATE_FORMATS,
      useValue: MAT_MOMENT_DATE_FORMATS
    }
  ],
  exports: [
    ...SHARED_DIRECTIVES,
    ...SHARED_PIPES,
    ...SHARED_COMPONENTS,
    ...MAT_MODULES,
    ...SHARED_MODULES,
    QuillModule,
    TranslateModule
  ],
  schemas: [CUSTOM_ELEMENTS_SCHEMA],
  entryComponents: [...DATA_GRID_RENDERERS]
})
export class SharedModule {}
