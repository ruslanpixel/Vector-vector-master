import { HttpClient, HttpResponse } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { DomSanitizer, SafeUrl } from '@angular/platform-browser';
import {
  ChangeStagesTreeParentsModel,
  DocumentInfoModel,
  DocumentWithRelationModel,
  ImageResizeOptionEnum,
  MarkOldModel,
  PaginationQueryParamsInterface,
  PoorMarkModel,
  PoorProjectStagesTree,
  ProjectEconomicDataModel,
  ProjectModel,
  ProjectStagesTree,
  QueryParameterInterface,
  StageIndexesModel,
  TotalBalanceModel,
  TotalEmployeeHoursModel
} from '@app/declarations';
import { combineQueryParams } from '@app/functions';
import { isNullOrUndefined } from '@app/functions/is-null-or-undefined.function';
import { convertDateForBackend, parseDateFromBackend } from '@app/functions/time-converter.function';
import { MarksStorageService } from '@app/services/marks-storage.service';
import { environment } from '@environment';
import { combineLatest, Observable } from 'rxjs';
import { first, map } from 'rxjs/operators';

@Injectable({
  providedIn: 'root'
})
export class ProjectsRequestsService {
  protected baseUrl: string = `${environment.apiPrefix}/Projects`;

  constructor(
    private readonly http: HttpClient,
    private readonly marksStorageService: MarksStorageService,
    private readonly sanitizer: DomSanitizer
  ) {}

  public getStagesTreeWithoutStageMarks(projectId: string): Observable<ProjectStagesTree[]> {
    return this.getStagesTree(projectId, { withStageMarks: false });
  }

  public getStagesTreeWithStageMarks(projectId: string): Observable<ProjectStagesTree[]> {
    return this.getStagesTree(projectId, { withStageMarks: true });
  }

  public getAll(): Observable<ProjectModel[]> {
    return this.http.get<ProjectModel[]>(`${this.baseUrl}/list`);
  }

  public post(project: Partial<ProjectModel>): Observable<ProjectModel> {
    return this.http
      .post<ProjectModel>(`${this.baseUrl}`, {
        ...project,
        startDate: convertDateForBackend(project.startDate),
        endDate: convertDateForBackend(project.endDate)
      })
      .pipe(
        map(serverProject => {
          serverProject.dateRange = {
            start: parseDateFromBackend(serverProject.startDate),
            end: parseDateFromBackend(serverProject.endDate)
          };
          return serverProject;
        })
      );
  }

  public get(projectId: string): Observable<ProjectModel> {
    return this.http.get<ProjectModel>(`${this.baseUrl}/${projectId}`).pipe(
      map(serverProject => {
        serverProject.dateRange = {
          start: parseDateFromBackend(serverProject.startDate),
          end: parseDateFromBackend(serverProject.endDate)
        };
        return serverProject;
      })
    );
  }

  public put(project: ProjectModel): Observable<void> {
    return this.http.put<void>(`${this.baseUrl}/${project.id}`, {
      ...project,
      startDate: convertDateForBackend(project.startDate),
      endDate: convertDateForBackend(project.endDate)
    });
  }

  public getDocuments(projectId: string): Observable<DocumentInfoModel[]> {
    return this.http.get<DocumentInfoModel[]>(`${this.baseUrl}/${projectId}/documents`);
  }

  public getAllDocuments(
    projectId: string,
    params?: PaginationQueryParamsInterface
  ): Observable<HttpResponse<DocumentWithRelationModel[]>> {
    return this.http.get<DocumentWithRelationModel[]>(
      `${this.baseUrl}/${projectId}/all-documents${combineQueryParams(params)}`,
      {
        observe: 'response'
      }
    );
  }

  public postAttachDocuments(projectId: string, documentsIds: string[]): Observable<void> {
    return this.http.post<void>(`${this.baseUrl}/${projectId}/attach-documents`, documentsIds);
  }

  public postDetachDocuments(projectId: string, documentsIds: string[]): Observable<void> {
    return this.http.post<void>(`${this.baseUrl}/${projectId}/detach-documents`, documentsIds);
  }

  public getEmployeeTimeExpenses(projectId: string): Observable<TotalEmployeeHoursModel[]> {
    return this.http.get<TotalEmployeeHoursModel[]>(`${this.baseUrl}/${projectId}/employee-hours`);
  }

  public getTotalBalance(projectId: string): Observable<TotalBalanceModel> {
    return this.http.get<TotalBalanceModel>(`${this.baseUrl}/${projectId}/total-balance`);
  }

  public getStageIndexes(projectId: string): Observable<StageIndexesModel> {
    return this.http.get<StageIndexesModel>(`${this.baseUrl}/${projectId}/stage-indexes-tree`);
  }

  public getEconomicData(projectId: string): Observable<ProjectEconomicDataModel> {
    return this.http.get<ProjectEconomicDataModel>(`${this.baseUrl}/${projectId}/economic-data`);
  }

  public getImage(
    projectId: string,
    width: number = 140,
    height: number = 163,
    resizeOption: ImageResizeOptionEnum = ImageResizeOptionEnum.AddBackgroundStripes,
    backgroundColorHex: string = '#FFFFFFFF'
  ): Observable<SafeUrl> {
    const params: QueryParameterInterface = {
      Width: width,
      Height: height,
      ResizeOption: resizeOption,
      BackgroundColor: backgroundColorHex
    };
    return this.http
      .get(`${this.baseUrl}/${projectId}/image${combineQueryParams(params)}`, {
        responseType: 'blob'
      })
      .pipe(
        map(res => {
          return this.sanitizer.bypassSecurityTrustUrl(URL.createObjectURL(res));
        })
      );
  }

  public putImage(projectId: string, file: File): Observable<void> {
    const formData: FormData = new FormData();
    formData.append('file', file);
    return this.http.put<void>(`${this.baseUrl}/${projectId}/image`, formData);
  }

  public deleteImage(projectId: string): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/${projectId}/image`);
  }

  public postChangeTreeParent(changeTreeParents: ChangeStagesTreeParentsModel): Observable<void> {
    return this.http.post<void>(`${this.baseUrl}/change-tree-parents`, changeTreeParents);
  }

  public postSoftDocuments(projectId: string, documentsIds: string[]): Observable<void> {
    return this.http.post<void>(`${this.baseUrl}/${projectId}/soft-documents`, documentsIds);
  }

  public deleteSoftDocument(projectId: string, documentId: string): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/${projectId}/soft-documents/${documentId}`);
  }

  public getName(projectId: string): Observable<string> {
    return this.http.get(`${this.baseUrl}/${projectId}/name`, {
      responseType: 'text'
    });
  }

  private getStagesTree(projectId: string, params: QueryParameterInterface): Observable<ProjectStagesTree[]> {
    return combineLatest([
      this.marksStorageService.marks$,
      this.http.get<PoorProjectStagesTree[]>(`${this.baseUrl}/${projectId}/stages-tree${combineQueryParams(params)}`)
    ]).pipe(
      first(),
      map(([richMarkModels, poorModels]) => {
        const getRichMarkModel: (poorMark: PoorMarkModel) => MarkOldModel = (poorMark: PoorMarkModel): MarkOldModel => {
          const richMark: MarkOldModel = richMarkModels.find(mark => mark.id === poorMark.markId);
          if (!isNullOrUndefined(richMark)) {
            richMark.tasksCount = poorMark.tasksCount;
          }
          return richMark;
        };

        const preprocess: (models: PoorProjectStagesTree[]) => ProjectStagesTree[] = (
          models: PoorProjectStagesTree[]
        ): ProjectStagesTree[] =>
          models.map(model => {
            const projectStagesTreeNode: ProjectStagesTree = {
              id: model.id,
              name: model.name,
              description: model.description,
              cost: model.cost,
              dateRange: {
                start: parseDateFromBackend(model.dateRange.start),
                end: parseDateFromBackend(model.dateRange.end)
              },
              tasksCount: model.tasksCount,
              incomesCount: model.incomesCount,
              expensesCount: model.expensesCount,
              documentsCount: model.documentsCount,
              stageMarksCount: model.stageMarksCount,
              children: preprocess(model.children),
              isSpecial: model.isSpecial
            };

            if (params.withStageMarks === true) {
              projectStagesTreeNode.marks = model.stageMarks.map(poorMark => ({
                id: poorMark.id,
                mark: getRichMarkModel(poorMark)
              }));
            }

            return projectStagesTreeNode;
          });

        return preprocess(poorModels);
      })
    );
  }
}
