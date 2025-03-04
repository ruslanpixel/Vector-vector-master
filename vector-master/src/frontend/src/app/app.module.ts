import { CommonModule, registerLocaleData } from '@angular/common';
import { HTTP_INTERCEPTORS, HttpClient, HttpClientModule } from '@angular/common/http';
import localeRu from '@angular/common/locales/ru';
import { LOCALE_ID, ModuleWithProviders, NgModule } from '@angular/core';
import { MAT_MOMENT_DATE_FORMATS, MomentDateAdapter } from '@angular/material-moment-adapter';
import { DateAdapter, MAT_DATE_FORMATS, MAT_DATE_LOCALE } from '@angular/material/core';
import { MAT_DIALOG_DEFAULT_OPTIONS, MatDialogConfig } from '@angular/material/dialog';
import { BrowserAnimationsModule } from '@angular/platform-browser/animations';
import { AppRoutingModule } from '@app/app-routing.module';
import { AppComponent } from '@app/app.component';
import { ContactTooltipComponent } from '@app/shared/components/contact-tooltip/contact-tooltip.component';
import { FilterSelectorComponent } from '@app/shared/components/filter-selector/filter-selector.component';
import {
  CounterpartiesState,
  CurrentMarkParametersState,
  CurrentMarkState,
  CurrentMasterStageMarkState,
  CurrentProjectState,
  CurrentRoleState,
  CurrentStageState,
  CurrentUserState,
  DateCommentsState,
  MarkEditorState,
  MarksTreeState,
  MasterStageMarkState,
  PerformerSelectState,
  PermissionsState,
  PlanningAvailableFilterValuesState,
  PlanningDataState,
  PlanningFilterState,
  PlanningLegendState,
  PlanningServiceTasksState,
  PlanningTimeFundState,
  RolesState,
  ServiceTasksState,
  StageMarkDetailState,
  TaskCardsState,
  TaskDetailDatesState,
  TaskDetailState,
  TeamsState,
  TemplateTasksState,
  UserSettingsState,
  UsersState
} from '@app/stores';
import { environment } from '@environment';
import { AuthModule } from '@meistersoft/auth-client';
import { TranslateLoader, TranslateModule } from '@ngx-translate/core';
import { TranslateHttpLoader } from '@ngx-translate/http-loader';
import { NgxsModule } from '@ngxs/store';
import { NgxsResetPluginModule } from 'ngxs-reset-plugin';

import { DialogsModule } from './dialogs/dialogs.module';
import { DrawersModule } from './drawers/drawers.module';
import { ForbiddenInterceptor } from './interceptors/forbidden.interceptor';
import { ModalsModule } from './modals/modals.module';
import { TimeFundTeamLegendCellComponent } from './sections/planning-page/components';
import { TimeFundComponent } from './sections/planning-page/components/time-fund/time-fund.component';
import { LoadingOverlayComponent, NoRowsOverlayComponent } from './shared/components/table-overlays';
import { ToastsModule } from './toasts/toasts.module';

export function HttpLoaderFactory(http: HttpClient): TranslateHttpLoader {
  return new TranslateHttpLoader(http, '/assets/i18n/', '.json');
}

registerLocaleData(localeRu);

const dialogOptions: MatDialogConfig = {
  closeOnNavigation: true,
  disableClose: true,
  hasBackdrop: true,
  data: null
};

const ENTRY_COMPONENTS: any[] = [
  FilterSelectorComponent,
  ContactTooltipComponent,
  NoRowsOverlayComponent,
  LoadingOverlayComponent,
  TimeFundComponent,
  TimeFundTeamLegendCellComponent
];

const AUTH_MODULE: ModuleWithProviders<AuthModule> = AuthModule.forRoot({
  baseUrl: `${environment.apiPrefix}/Auth`,
  authRouteUrl: '/login',
  whitelistedDomains: []
});

const TRANSLATE_MODULE: ModuleWithProviders<TranslateModule> = TranslateModule.forRoot({
  loader: {
    provide: TranslateLoader,
    useFactory: HttpLoaderFactory,
    deps: [HttpClient]
  }
});

const NGXS_STORES: any[] = [
  UserSettingsState,
  CurrentUserState,
  PermissionsState,
  CurrentProjectState,
  CurrentStageState,
  ServiceTasksState,
  UsersState,
  RolesState,
  CurrentRoleState,
  TeamsState,
  PlanningFilterState,
  PlanningDataState,
  PlanningLegendState,
  PlanningAvailableFilterValuesState,
  PlanningTimeFundState,
  PlanningServiceTasksState,
  MasterStageMarkState,
  CurrentMasterStageMarkState,
  TaskDetailState,
  TaskDetailDatesState,
  PerformerSelectState,
  TemplateTasksState,
  StageMarkDetailState,
  MarksTreeState,
  MarkEditorState,
  CurrentMarkState,
  CurrentMarkParametersState,
  TaskCardsState,
  CounterpartiesState,
  PlanningTimeFundState,
  DateCommentsState
];

@NgModule({
  declarations: [AppComponent],
  imports: [
    AUTH_MODULE,
    TRANSLATE_MODULE,
    NgxsModule.forRoot(NGXS_STORES, {
      developmentMode: !environment.production
    }),
    NgxsResetPluginModule.forRoot(),
    BrowserAnimationsModule,
    AppRoutingModule,
    HttpClientModule,
    CommonModule,
    DrawersModule,
    DialogsModule,
    ModalsModule,
    ToastsModule
  ],
  providers: [
    { provide: LOCALE_ID, useValue: 'ru-RU' },
    { provide: DateAdapter, useClass: MomentDateAdapter, deps: [MAT_DATE_LOCALE] },
    { provide: MAT_DATE_FORMATS, useValue: MAT_MOMENT_DATE_FORMATS },
    { provide: MAT_DIALOG_DEFAULT_OPTIONS, useValue: dialogOptions },
    { provide: HTTP_INTERCEPTORS, useClass: ForbiddenInterceptor, multi: true }
  ],
  bootstrap: [AppComponent],
  entryComponents: [...ENTRY_COMPONENTS]
})
export class AppModule {}
