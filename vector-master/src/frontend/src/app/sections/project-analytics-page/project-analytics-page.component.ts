import { HttpErrorResponse } from '@angular/common/http';
import { ChangeDetectionStrategy, Component, OnInit, ViewEncapsulation } from '@angular/core';
import {
  ProjectModel,
  TotalBalanceModel,
  TotalEmployeeHoursAndMinutesModel,
  TotalEmployeeHoursModel
} from '@app/declarations';
import { getUserTextRepresentation, minutesToHoursAndMinutes, notNil } from '@app/functions';
import { AlertService, ProjectsRequestsService } from '@app/services';
import { SelectedProjectService } from '@app/services/selected-project.service';
import { ColumnDeclaration } from '@app/shared/components';
import { forkJoin, Observable, ReplaySubject } from 'rxjs';
import { first, map, switchMap, tap } from 'rxjs/operators';

@Component({
  selector: 'app-project-analytics-page',
  templateUrl: './project-analytics-page.component.html',
  styleUrls: ['./project-analytics-page.component.scss'],
  encapsulation: ViewEncapsulation.Emulated,
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class ProjectAnalyticsPageComponent implements OnInit {
  public dataSource: TotalEmployeeHoursAndMinutesModel[] = [];
  public totalBalance: TotalBalanceModel = null;
  public isLoading$: ReplaySubject<boolean> = new ReplaySubject(1);
  public currency: string;

  public readonly columns: ColumnDeclaration[] = [
    {
      title: 'Сотрудник',
      path: 'employee',
      postprocessor: getUserTextRepresentation
    },
    {
      title: 'Запланированное время',
      path: 'totalPlannedMinutes'
    },
    {
      title: 'Фактическое время',
      path: 'totalActualMinutes'
    }
  ];

  constructor(
    private readonly projectsRequestsService: ProjectsRequestsService,
    private readonly selectedProjectService: SelectedProjectService,
    private readonly alertService: AlertService
  ) {}

  public ngOnInit(): void {
    this.isLoading$.next(true);
    this.selectedProjectService.selectedProject$
      .pipe(
        notNil(),
        first(),
        map((project: ProjectModel) => project.id),
        switchMap((projectId: string) => {
          const timeExpenses: Observable<
            TotalEmployeeHoursModel[]
          > = this.projectsRequestsService.getEmployeeTimeExpenses(projectId).pipe(
            tap(
              (employeeTotalHoursModels: TotalEmployeeHoursModel[]) =>
                (this.dataSource = employeeTotalHoursModels.map((model: TotalEmployeeHoursModel) => {
                  return {
                    ...model,
                    totalActualMinutes: minutesToHoursAndMinutes(model.totalActualMinutes),
                    totalPlannedMinutes: minutesToHoursAndMinutes(model.totalPlannedMinutes)
                  };
                }))
            )
          );
          const totalBalance: Observable<TotalBalanceModel> = this.projectsRequestsService
            .getTotalBalance(projectId)
            .pipe(tap((model: TotalBalanceModel) => (this.totalBalance = model)));
          const projectCurrency: Observable<ProjectModel> = this.projectsRequestsService
            .get(projectId)
            .pipe(tap((project: ProjectModel) => (this.currency = project.currency)));

          return forkJoin(timeExpenses, totalBalance, projectCurrency);
        })
      )
      .subscribe(
        () => this.isLoading$.next(false),
        (error: HttpErrorResponse) => this.alertService.error(error.message, error.status.toString())
      );
  }
}
