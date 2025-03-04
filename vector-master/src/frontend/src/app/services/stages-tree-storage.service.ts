import { HttpErrorResponse } from '@angular/common/http';
import { Injectable, OnDestroy } from '@angular/core';
import { MatDialog } from '@angular/material/dialog';
import {
  ChangeStagesTreeParentsModel,
  Duration,
  ProjectModel,
  ProjectStagesTree,
  StageIndexElementModel,
  StageIndexesModel,
  StageModel,
  StageParentMoveModel
} from '@app/declarations';
import { StagesTreeMode } from '@app/declarations/enums/stages-tree-mode.enum';
import { PlaneTreeNode } from '@app/declarations/interfaces/plane-tree-node.interface';
import { StagesTreeAddMarksAction } from '@app/declarations/interfaces/stages-tree-add-marks-action.interface';
import { StageExpandableTreeModel } from '@app/declarations/models/stage-expandable-tree.model';
import { CreateStageComponent } from '@app/dialogs/create-stage/create-stage.component';
import { isNullOrUndefined } from '@app/functions/is-null-or-undefined.function';
import { notNil } from '@app/functions/rxjs-operators/not-nil';
import { requestWrapper } from '@app/functions/rxjs-operators/request-wrapper';
import { sortTreeByStagesIndexes } from '@app/functions/sort-tree-by-stage-indexes.function';
import { stringFilterPredicate } from '@app/functions/string-filter-predicate.function';
import { AddingStageMarksManyService } from '@app/services/adding-stage-marks-many.service';
import { SelectedProjectService } from '@app/services/selected-project.service';
import { isAfter, isBefore } from 'date-fns';
import { Guid } from 'guid-typescript';
import { isNil } from 'lodash';
import { BehaviorSubject, combineLatest, forkJoin, Observable, of, Subject } from 'rxjs';
import { multiScan } from 'rxjs-multi-scan';
import {
  distinctUntilChanged,
  filter,
  first,
  map,
  shareReplay,
  switchMap,
  take,
  takeUntil,
  tap,
  withLatestFrom
} from 'rxjs/operators';

import { AlertService } from './alert.service';
import { ProjectsRequestsService } from './requests/projects-requests.service';
import { StagesRequestsService } from './requests/stages-requests.service';
import { StagesTreeActsUpdatesService } from './stages-tree-acts-updates.service';

interface StagesTreeChangeElementsParams {
  from: number;
  to: number;
  draggableIndex: number;
  isNewLevel: boolean;
}

interface StagesTreeAddStageAction {
  parentId: string;
  stage: StageModel;
}

interface StagesTreeEnrichStageAction {
  stageId: string;
  backendId: string;
}

@Injectable({
  providedIn: 'root'
})
/** @deprecated remove with old project pages */
export class StagesTreeStorageService implements OnDestroy {
  private readonly restoreSavedState$: Subject<StageExpandableTreeModel[]> = new Subject<StageExpandableTreeModel[]>();
  private readonly unsubscribe$: Subject<void> = new Subject();
  private readonly refresh$: Subject<ProjectStagesTree[]> = new Subject();
  private readonly expandStage$: Subject<PlaneTreeNode> = new Subject();
  private readonly filter$: BehaviorSubject<string> = new BehaviorSubject('');
  private readonly addStage$: Subject<StagesTreeAddStageAction> = new Subject<StagesTreeAddStageAction>();
  private readonly enrichStage$: Subject<StagesTreeEnrichStageAction> = new Subject<StagesTreeEnrichStageAction>();
  private readonly removeStage$: Subject<string> = new Subject<string>();
  private readonly editStage$: Subject<PlaneTreeNode> = new Subject<PlaneTreeNode>();
  private readonly addStageMarksFromDialog$: Observable<StagesTreeAddMarksAction>;
  private readonly addStageMarks$: Subject<StagesTreeAddMarksAction> = new Subject<StagesTreeAddMarksAction>();
  private readonly deleteStageMark$: Subject<string> = new Subject<string>();

  public mode: BehaviorSubject<StagesTreeMode> = new BehaviorSubject(StagesTreeMode.Default);
  public adjustedFilter: Observable<string>;
  public readonly isLoading: BehaviorSubject<boolean> = new BehaviorSubject<boolean>(true);

  public readonly tree$: Observable<PlaneTreeNode[]>;

  private readonly selectedStageId$: BehaviorSubject<string> = new BehaviorSubject<string>(null);
  public selectedStage$: Observable<PlaneTreeNode | null>;

  private readonly hierarchicalTree$: Observable<StageExpandableTreeModel[]>;
  private readonly savedState$: Observable<StageExpandableTreeModel[]>;
  private static readonly rootSectionName: string = 'root';

  constructor(
    private readonly selectedProjectService: SelectedProjectService,
    private readonly stagesRequestsService: StagesRequestsService,
    private readonly projectsRequestsService: ProjectsRequestsService,
    private readonly alertService: AlertService,
    private readonly dialog: MatDialog,
    private readonly addingStageMarksManyService: AddingStageMarksManyService,
    private readonly stagesTreeActsUpdatesService: StagesTreeActsUpdatesService
  ) {
    this.adjustedFilter = combineLatest([this.filter$, this.mode]).pipe(
      map(([filterValue, mode]) => (mode === StagesTreeMode.Editing ? '' : filterValue))
    );

    this.addStageMarksFromDialog$ = this.addingStageMarksManyService.addedMarks$.pipe(
      takeUntil(this.unsubscribe$),
      notNil()
    );

    this.hierarchicalTree$ = multiScan(
      this.restoreSavedState$,
      (_, value) => value,
      this.refresh$,
      (_, value) => this.refreshReducer(value),
      this.expandStage$,
      (store, value) => this.toggleStageExpansionReducer(store, value),
      this.addStage$,
      (store, value) => this.addStageReducer(store, value),
      this.enrichStage$,
      (store, value) => this.enrichStageReducer(store, value),
      this.removeStage$,
      (store, value) => this.removeStageReducer(store, value),
      this.editStage$,
      (store, value) => this.editStageReducer(store, value),
      this.addStageMarksFromDialog$,
      (store, value) => this.addStageMarksReducer(store, value),
      this.addStageMarks$,
      (store, value) => this.addStageMarksReducer(store, value),
      this.deleteStageMark$,
      (store, value) => this.deleteStageMarkReducer(store, value),
      []
    ).pipe(shareReplay(1));

    this.tree$ = combineLatest([this.filter$, this.mode, this.hierarchicalTree$]).pipe(
      takeUntil(this.unsubscribe$),
      map(([filterValue, mode, hierarchicalTree]: [string, StagesTreeMode, StageExpandableTreeModel[]]) =>
        this.filterTransformation(filterValue, mode, hierarchicalTree)
      ),
      map((hierarchicalTree: StageExpandableTreeModel[]) => this.transformToPlaneTree(hierarchicalTree)),
      shareReplay(1)
    );

    this.savedState$ = this.mode
      .pipe(
        takeUntil(this.unsubscribe$),
        filter(mode => mode === StagesTreeMode.Editing)
      )
      .pipe(
        withLatestFrom(this.hierarchicalTree$),
        map(([_, value]) => value),
        shareReplay(1)
      );

    this.selectedStage$ = combineLatest([this.selectedStageId$, this.tree$]).pipe(
      takeUntil(this.unsubscribe$),
      map(([targetId, planeTree]) => (targetId === null ? null : planeTree.find(element => element.id === targetId))),
      shareReplay(1)
    );

    this.savedState$.subscribe();

    this.stagesTreeActsUpdatesService.incomesUpdates$
      .pipe(withLatestFrom(this.selectedStage$))
      .subscribe(([incomesCount, selectedStage]) => {
        selectedStage.incomesCount = incomesCount;
        this.editStage$.next(selectedStage);
      });

    this.stagesTreeActsUpdatesService.expensesUpdates$
      .pipe(withLatestFrom(this.selectedStage$))
      .subscribe(([expensesCount, selectedStage]) => {
        selectedStage.expensesCount = expensesCount;
        this.editStage$.next(selectedStage);
      });

    this.stagesTreeActsUpdatesService.documentsUpdates$
      .pipe(withLatestFrom(this.selectedStage$))
      .subscribe(([documentsCount, selectedStage]) => {
        selectedStage.documentsCount = documentsCount;
        this.editStage$.next(selectedStage);
      });

    this.selectedProjectService.selectedProjectId$
      .pipe(
        distinctUntilChanged(),
        switchMap(() => this.initialize()),
        takeUntil(this.unsubscribe$)
      )
      .subscribe((result: ProjectStagesTree[]) => {
        this.refresh$.next(result);
        this.isLoading.next(false);
      });
  }

  public ngOnDestroy(): void {
    this.unsubscribe$.next();
    this.unsubscribe$.complete();
  }

  public changeElementsOrder(action: StagesTreeChangeElementsParams): void {
    this.tree$
      .pipe(
        first(),
        map((tree: PlaneTreeNode[]) => {
          const isMoveToFirstElement: boolean = action.to === 0;
          const movingElement: PlaneTreeNode = tree[action.from];
          const moveToElement: PlaneTreeNode =
            action.draggableIndex >= action.to && !isMoveToFirstElement ? tree[action.to - 1] : tree[action.to];
          const isMovingRootElement: boolean = movingElement.parentId === StagesTreeStorageService.rootSectionName;
          const isMoveToRootElement: boolean =
            isMoveToFirstElement || moveToElement.parentId === StagesTreeStorageService.rootSectionName;
          const isMovingWithinSubStage: boolean =
            !action.isNewLevel &&
            !isMovingRootElement &&
            !isMoveToRootElement &&
            movingElement.parentId === moveToElement.parentId;

          const isMovingRootStages: boolean = isMovingRootElement && !action.isNewLevel;
          if (isMovingRootStages) {
            movingElement.parentId = StagesTreeStorageService.rootSectionName;
          }

          const isMovingRootElementToItsChild: boolean =
            isMovingRootElement && movingElement.id === moveToElement.parentId;

          if (isMovingRootElementToItsChild) {
            this.alertService.error('Невозможно вложить родительский этап в подэтап этого же родителя');
            return;
          }

          const parentElementDatesNotInAvailableRange: boolean =
            !isMovingWithinSubStage &&
            !isMovingRootStages &&
            (isBefore(movingElement.startDate, moveToElement.startDate) ||
              isAfter(movingElement.endDate, moveToElement.endDate));
          if (parentElementDatesNotInAvailableRange) {
            this.alertService.error('Вложенный элемент выходит за сроки родителя');
            return;
          }

          const parentTypeIsNotAvailable: boolean = moveToElement.isSpecial && !movingElement.isSpecial;
          if (parentTypeIsNotAvailable) {
            this.alertService.error('Вложенный элемент не соответствует типу родителя');
            return;
          }

          const neighbourTypeIsNotAvailable: boolean = moveToElement.associatedHierarchicalModel.children.some(
            (item: StageExpandableTreeModel) => {
              return item.isSpecial !== movingElement.isSpecial;
            }
          );
          if (neighbourTypeIsNotAvailable && !isMovingRootStages) {
            this.alertService.error('Вложенный элемент не соответствует типам элементов родителя');
            return;
          }

          if (action.isNewLevel) {
            movingElement.parentId = moveToElement.id;
          }

          const swapped: PlaneTreeNode[] = StagesTreeStorageService.swap(tree, action);
          const restoredTree: ProjectStagesTree[] = StagesTreeStorageService.restoreTree(swapped);

          this.refresh$.next(restoredTree);
        })
      )
      .subscribe();
  }

  public canInsertAtIndex(node: PlaneTreeNode, draggableIndex: number, index: number): Observable<boolean> {
    return this.tree$.pipe(
      map(tree => {
        const isFirstElement: boolean = index === 0;
        if (isFirstElement) {
          return false;
        }

        const targetElement: PlaneTreeNode = draggableIndex >= index ? tree[index - 1] : tree[index];

        let hasParentToChildRelation: boolean;
        let currentElement: StageExpandableTreeModel = targetElement.associatedHierarchicalModel;

        if (isBefore(node.startDate, targetElement.startDate) || isAfter(node.endDate, targetElement.endDate)) {
          return false;
        }

        do {
          hasParentToChildRelation = currentElement.id === node.id;
          currentElement = currentElement.parent;
        } while (currentElement !== null && !hasParentToChildRelation);

        return !hasParentToChildRelation;
      }),
      first()
    );
  }

  public applyFilter(filterValue: string): void {
    this.filter$.next(filterValue);
  }

  public toggleStageExpansion(stage: PlaneTreeNode): void {
    this.expandStage$.next(stage);
  }

  public toggleStageExpansionReducer(
    store: StageExpandableTreeModel[],
    stage: PlaneTreeNode
  ): StageExpandableTreeModel[] {
    const recursiveExpandedSearch: (nodes: StageExpandableTreeModel[]) => StageExpandableTreeModel[] = (
      nodes: StageExpandableTreeModel[]
    ): StageExpandableTreeModel[] => {
      return nodes.map(
        (element: StageExpandableTreeModel): StageExpandableTreeModel => ({
          ...element,
          children: recursiveExpandedSearch(element.children),
          isExpanded: element.id === stage.id ? !element.isExpanded : element.isExpanded
        })
      );
    };

    return recursiveExpandedSearch(store);
  }

  public changeMode(mode: StagesTreeMode): void {
    this.mode.next(mode);
  }

  public cancelChanges(): void {
    this.savedState$.pipe(first()).subscribe(value => {
      this.restoreSavedState$.next(value);
      this.changeMode(StagesTreeMode.Default);
    });
  }

  public applyChanges(): void {
    const currentPlaneState$: Observable<PlaneTreeNode[]> = this.tree$;
    const oldPlaneState$: Observable<PlaneTreeNode[]> = this.savedState$.pipe(
      map(state => this.transformToPlaneTree(state))
    );

    combineLatest([
      this.selectedProjectService.selectedProjectId$,
      currentPlaneState$,
      oldPlaneState$,
      this.getStageIndexesModel()
    ])
      .pipe(
        first(),
        switchMap(([projectId, currentState, previousState, tree]) => {
          const idsMap: Map<string, string> = new Map<string, string>();
          previousState.forEach((element: PlaneTreeNode) => idsMap.set(element.id, element.parentId));

          const parentMoves: StageParentMoveModel[] = [];
          currentState.forEach((element: PlaneTreeNode) => {
            const oldParentId: string = idsMap.get(element.id);
            const newParentId: string = element.parentId;
            if (oldParentId !== newParentId) {
              parentMoves.push({
                stageId: element.id,
                oldParentStageId: oldParentId === StagesTreeStorageService.rootSectionName ? null : oldParentId,
                newParentStageId: newParentId === StagesTreeStorageService.rootSectionName ? null : newParentId
              });
            }
          });

          const changeStagesTreeParents: ChangeStagesTreeParentsModel = {
            projectId,
            parentMoves,
            tree
          };

          return this.projectsRequestsService.postChangeTreeParent(changeStagesTreeParents);
        })
      )
      .subscribe({
        next: (): void => this.changeMode(StagesTreeMode.Default),
        error: (error: HttpErrorResponse): void => {
          this.alertService.error(error.message);
          this.cancelChanges();
        }
      });
  }

  public addStage(parentId: string = StagesTreeStorageService.rootSectionName): void {
    const projectDuration$: Observable<Duration> = this.selectedProjectService.selectedProject$.pipe(
      first(),
      map((project: ProjectModel) => ({
        start: project.startDate,
        end: project.endDate
      }))
    );

    const parentDuration$: Observable<Duration> = this.tree$.pipe(
      first(),
      map((planeTree: PlaneTreeNode[]) => {
        const stage: PlaneTreeNode = planeTree.find(element => element.id === parentId);
        return !isNullOrUndefined(stage) ? { start: stage.startDate, end: stage.endDate } : null;
      })
    );

    const isRoot: boolean = parentId === StagesTreeStorageService.rootSectionName;

    const duration$: Observable<Duration> = isRoot ? projectDuration$ : parentDuration$;

    let stageId: string;
    forkJoin(duration$, this.tree$.pipe(first()))
      .pipe(
        switchMap(([duration, tree]) => {
          const parent: PlaneTreeNode = tree.find(item => item.id === parentId);
          const hasNeighbour: boolean = !isRoot && parent.associatedHierarchicalModel.children.length > 0;
          const hasSpecialNeighbour: boolean =
            hasNeighbour && parent.associatedHierarchicalModel.children.some(item => item.isSpecial);
          const isSpecial: boolean = !isRoot && (parent.isSpecial || hasSpecialNeighbour);
          const isAvalibleChangeOfType: boolean = !isRoot && !hasNeighbour && !parent.isSpecial;

          return this.dialog
            .open(CreateStageComponent, {
              data: { duration, isAvalibleChangeOfType, isSpecial }
            })
            .afterClosed();
        }),
        filter(result => !!result),
        switchMap(stage => forkJoin([of(stage), this.selectedProjectService.selectedProject$.pipe(take(1))])),
        switchMap(([stage, project]) => {
          stageId = Guid.create().toString();
          this.addStage$.next({
            parentId,
            stage: {
              ...stage,
              id: stageId
            }
          });

          if (parentId !== StagesTreeStorageService.rootSectionName) {
            return this.stagesRequestsService.post(stage, project.id, parentId);
          } else {
            return this.stagesRequestsService.post(stage, project.id);
          }
        }),
        tap(resultStage => {
          this.enrichStage$.next({
            stageId,
            backendId: resultStage.id
          });

          this.selectedStageId$.pipe(first()).subscribe(selectedStageId => {
            if (selectedStageId === stageId) {
              this.selectedStageId$.next(resultStage.id);
            }
          });
        }),
        switchMap(() => forkJoin([this.getStageIndexesModel(), this.selectedProjectService.selectedProjectId$])),
        switchMap(([tree, projectId]) => {
          const changeStagesTreeParents: ChangeStagesTreeParentsModel = {
            projectId,
            parentMoves: [],
            tree
          };

          return this.projectsRequestsService.postChangeTreeParent(changeStagesTreeParents);
        })
      )
      .subscribe();
  }

  public editStage(stageTreeModel: PlaneTreeNode): void {
    const projectDuration$: Observable<Duration> = this.selectedProjectService.selectedProject$.pipe(
      first(),
      map(project => ({
        start: project.startDate,
        end: project.endDate
      }))
    );

    const parentDuration$: Observable<Duration> = this.tree$.pipe(
      first(),
      map(planeTree => {
        const stage: PlaneTreeNode = planeTree.find(element => element.id === stageTreeModel.parentId);
        return !isNullOrUndefined(stage) ? { start: stage.startDate, end: stage.endDate } : null;
      })
    );

    const isRoot: boolean = stageTreeModel.parentId === StagesTreeStorageService.rootSectionName;

    const duration$: Observable<Duration> = isRoot ? projectDuration$ : parentDuration$;

    forkJoin(this.stagesRequestsService.get(stageTreeModel.id), duration$, this.tree$.pipe(first()))
      .pipe(
        switchMap(([stage, duration, tree]) => {
          const hasIncomes: boolean = stageTreeModel.incomesCount > 0;
          const hasExpanses: boolean = stageTreeModel.expensesCount > 0;
          const hasDocuments: boolean = stageTreeModel.documentsCount > 0;

          const parent: PlaneTreeNode = tree.find(item => item.id === stageTreeModel.parentId);

          const hasNeighbour: boolean = !isRoot && parent.associatedHierarchicalModel.children.length > 1;
          const hasNoneSpecialChildren: boolean = stageTreeModel.associatedHierarchicalModel.children.some(
            item => !item.isSpecial
          );

          const hasActs: boolean = hasIncomes || hasExpanses || hasDocuments;
          const isAvalibleChangeOfType: boolean =
            !isRoot && !hasActs && !parent.isSpecial && !hasNoneSpecialChildren && !hasNeighbour;

          return this.dialog
            .open(CreateStageComponent, {
              data: {
                duration,
                stage,
                isAvalibleChangeOfType,
                isSpecial: stageTreeModel.isSpecial
              }
            })
            .afterClosed();
        }),
        first(),
        filter(result => !!result),
        tap(updatedModel => this.editStage$.next(updatedModel)),
        switchMap(updatedModel => this.stagesRequestsService.put(updatedModel))
      )
      .subscribe();
  }

  public removeStage(stageId: string): void {
    this.selectedStageId$
      .pipe(first())
      .pipe(
        switchMap(selectedStageId => {
          if (selectedStageId === stageId) {
            this.selectedStageId$.next(null);
          }

          this.removeStage$.next(stageId);
          return this.stagesRequestsService.delete(stageId).pipe(
            switchMap(() => forkJoin([this.getStageIndexesModel(), this.selectedProjectService.selectedProjectId$])),
            switchMap(([tree, projectId]) => {
              const changeStagesTreeParents: ChangeStagesTreeParentsModel = {
                projectId,
                parentMoves: [],
                tree
              };

              return this.projectsRequestsService.postChangeTreeParent(changeStagesTreeParents);
            })
          );
        })
      )
      .subscribe();
  }

  public addStageMarksToStage(marksCount: number = 1): void {
    this.selectedStage$.pipe(first()).subscribe(stage => {
      this.addStageMarks$.next({
        parentId: stage.id,
        marksCount
      });
    });
  }

  public deleteStageMarkFromStage(): void {
    this.selectedStage$.pipe(first()).subscribe(stage => {
      this.deleteStageMark$.next(stage.id);
    });
  }

  public selectStage(stageId: string): void {
    this.selectedStageId$.next(stageId);
  }

  public isStageSelected(stageId: string): Observable<boolean> {
    return this.selectedStageId$.pipe(
      first(),
      map(id => stageId === id)
    );
  }

  private editStageReducer(store: StageExpandableTreeModel[], value: PlaneTreeNode): StageExpandableTreeModel[] {
    const editMixin: Partial<StageExpandableTreeModel> = {
      name: value.name,
      description: value.description,
      cost: value.cost,
      startDate: value.startDate,
      endDate: value.endDate,
      isSpecial: value.isSpecial,
      incomesCount: value.incomesCount,
      expensesCount: value.expensesCount,
      documentsCount: value.documentsCount
    };

    const recursiveExpandedSearch: (nodes: StageExpandableTreeModel[]) => StageExpandableTreeModel[] = (
      nodes: StageExpandableTreeModel[]
    ): StageExpandableTreeModel[] => {
      return nodes.map((element: StageExpandableTreeModel) => {
        return element.id === value.id
          ? { ...element, ...editMixin }
          : { ...element, children: recursiveExpandedSearch(element.children) };
      });
    };

    return recursiveExpandedSearch(store);
  }

  private addStageMarksReducer(
    store: StageExpandableTreeModel[],
    value: StagesTreeAddMarksAction
  ): StageExpandableTreeModel[] {
    const recursiveExpandedSearch: (nodes: StageExpandableTreeModel[]) => StageExpandableTreeModel[] = (
      nodes: StageExpandableTreeModel[]
    ): StageExpandableTreeModel[] => {
      return nodes.map((element: StageExpandableTreeModel) => {
        if (element.id === value.parentId) {
          return { ...element, stageMarksCount: element.stageMarksCount += value.marksCount };
        }
        return { ...element, children: recursiveExpandedSearch(element.children) };
      });
    };

    return recursiveExpandedSearch(store);
  }

  private deleteStageMarkReducer(store: StageExpandableTreeModel[], stageId: string): StageExpandableTreeModel[] {
    const recursiveExpandedSearch: (nodes: StageExpandableTreeModel[]) => StageExpandableTreeModel[] = (
      nodes: StageExpandableTreeModel[]
    ): StageExpandableTreeModel[] => {
      return nodes.map(element => {
        if (element.id === stageId) {
          return { ...element, stageMarksCount: --element.stageMarksCount };
        }
        return { ...element, children: recursiveExpandedSearch(element.children) };
      });
    };

    return recursiveExpandedSearch(store);
  }

  private addStageReducer(
    store: StageExpandableTreeModel[],
    action: StagesTreeAddStageAction
  ): StageExpandableTreeModel[] {
    const newElement: (parent: StageExpandableTreeModel) => StageExpandableTreeModel = (
      parent: StageExpandableTreeModel | null
    ): StageExpandableTreeModel => ({
      id: action.stage.id,
      name: action.stage.name,
      cost: action.stage.cost,
      startDate: action.stage.startDate,
      endDate: action.stage.endDate,
      isExpanded: true,
      isVisible: true,
      isLoading: true,
      tasksCount: 0,
      incomesCount: 0,
      expensesCount: 0,
      documentsCount: 0,
      stageMarksCount: 0,
      parent,
      description: action.stage.description,
      children: [],
      isSpecial: action.stage.isSpecial
    });

    const recursiveExpandedSearch: (nodes: StageExpandableTreeModel[]) => StageExpandableTreeModel[] = (
      nodes: StageExpandableTreeModel[]
    ): StageExpandableTreeModel[] => {
      return nodes.map((element: StageExpandableTreeModel) => {
        const children: StageExpandableTreeModel[] =
          action.parentId === element.id
            ? [...element.children, newElement(element)]
            : recursiveExpandedSearch(element.children);

        return {
          ...element,
          children
        };
      });
    };

    return action.parentId === StagesTreeStorageService.rootSectionName
      ? [...store, newElement(null)]
      : recursiveExpandedSearch(store);
  }

  private enrichStageReducer(
    store: StageExpandableTreeModel[],
    action: StagesTreeEnrichStageAction
  ): StageExpandableTreeModel[] {
    const recursiveExpandedSearch: (nodes: StageExpandableTreeModel[]) => StageExpandableTreeModel[] = (
      nodes: StageExpandableTreeModel[]
    ): StageExpandableTreeModel[] => {
      return nodes.map(element => ({
        ...element,
        id: element.id === action.stageId ? action.backendId : element.id,
        isLoading: element.id === action.stageId ? false : element.isLoading,
        children: recursiveExpandedSearch(element.children)
      }));
    };

    return recursiveExpandedSearch(store);
  }

  private removeStageReducer(store: StageExpandableTreeModel[], stageId: string): StageExpandableTreeModel[] {
    const recursiveExpandedSearch: (nodes: StageExpandableTreeModel[]) => StageExpandableTreeModel[] = (
      nodes: StageExpandableTreeModel[]
    ): StageExpandableTreeModel[] => {
      return nodes
        .filter(element => element.id !== stageId)
        .map(element => ({
          ...element,
          children: recursiveExpandedSearch(element.children)
        }));
    };

    return recursiveExpandedSearch(store);
  }

  private refreshReducer(
    model: ProjectStagesTree[],
    parent: StageExpandableTreeModel | null = null
  ): StageExpandableTreeModel[] {
    return model.map(element => {
      const newElement: StageExpandableTreeModel = {
        id: element.id,
        name: element.name,
        cost: element.cost,
        startDate: element.dateRange.start,
        endDate: element.dateRange.end,
        parent,
        description: element.description,
        children: null,
        isExpanded: true,
        isVisible: true,
        isLoading: false,
        tasksCount: element.tasksCount,
        incomesCount: element.incomesCount,
        expensesCount: element.expensesCount,
        documentsCount: element.documentsCount,
        stageMarksCount: element.stageMarksCount,
        isSpecial: element.isSpecial
      };

      newElement.children = [...this.refreshReducer(element.children, newElement)];

      return newElement;
    });
  }

  private filterTransformation(
    filterValue: string,
    mode: StagesTreeMode,
    stageExpandableModels: StageExpandableTreeModel[]
  ): StageExpandableTreeModel[] {
    const isEditing: boolean = mode === StagesTreeMode.Editing;

    const recursiveStringFilter: (value: string, stageModel: StageExpandableTreeModel) => boolean = (
      value: string,
      stageModel: StageExpandableTreeModel
    ): boolean => {
      const hasMatch: boolean = stringFilterPredicate(value, stageModel.name);
      const childrenHasMatch: boolean = stageModel.children.some((childModel: StageExpandableTreeModel) =>
        recursiveStringFilter(value, childModel)
      );

      return hasMatch || childrenHasMatch;
    };

    const recursiveExpansionFilter: (
      models: StageExpandableTreeModel[],
      parentExpanded: boolean
    ) => StageExpandableTreeModel[] = (
      models: StageExpandableTreeModel[],
      parentExpanded: boolean
    ): StageExpandableTreeModel[] => {
      return models.map((model: StageExpandableTreeModel) => {
        const hasMatch: boolean = stringFilterPredicate(filterValue, model.name);
        const children: StageExpandableTreeModel[] = recursiveExpansionFilter(model.children, model.isExpanded);

        return {
          ...model,
          children,
          isExpanded: isEditing || (model.isExpanded && parentExpanded),
          isVisible:
            isEditing ||
            (parentExpanded &&
              (hasMatch ||
                children.some((child: StageExpandableTreeModel) => recursiveStringFilter(filterValue, child))))
        };
      });
    };

    return recursiveExpansionFilter(stageExpandableModels, true);
  }

  private transformToPlaneTree(model: StageExpandableTreeModel[]): PlaneTreeNode[] {
    const recursiveStageTransformation: (
      parentId: string,
      parentLabel: string,
      currentLevel: number,
      children: StageExpandableTreeModel[]
    ) => PlaneTreeNode[] = (
      parentId: string,
      parentLabel: string,
      currentLevel: number,
      children: StageExpandableTreeModel[]
    ): PlaneTreeNode[] => {
      const result: PlaneTreeNode[] = [];
      for (let i: number = 0; i < children.length; i++) {
        const child: StageExpandableTreeModel = children[i];
        if (child.isVisible) {
          const labelPart: string = (i + 1).toString();
          const pathLabel: string = parentLabel !== '' ? `${parentLabel}.${labelPart}` : labelPart;

          result.push({
            parentId,
            id: child.id,
            childId: i,
            name: child.name,
            cost: child.cost,
            startDate: child.startDate,
            endDate: child.endDate,
            description: child.description,
            pathLabel,
            isExpanded: child.isExpanded,
            isVisible: child.isVisible,
            isLoading: child.isLoading,
            tasksCount: child.tasksCount,
            incomesCount: child.incomesCount,
            expensesCount: child.expensesCount,
            documentsCount: child.documentsCount,
            stageMarksCount: child.stageMarksCount,
            hasChildren: child.children.length > 0,
            associatedHierarchicalModel: child,
            canDelete: child.children.length === 0 && child.stageMarksCount === 0,
            isSpecial: child.isSpecial
          });

          result.push(...recursiveStageTransformation(child.id, pathLabel, currentLevel + 1, child.children));
        }
      }

      return result;
    };

    return recursiveStageTransformation(StagesTreeStorageService.rootSectionName, '', 0, model);
  }

  private getStageIndexesModel(): Observable<StageIndexesModel> {
    return this.hierarchicalTree$.pipe(
      first(),
      map(tree => this.mapHierarchicalTreeToStageIndexElementModel(tree)),
      map(stagesTree => ({ stages: stagesTree }))
    );
  }

  private mapHierarchicalTreeToStageIndexElementModel(tree: StageExpandableTreeModel[]): StageIndexElementModel[] {
    return tree.map(element => ({
      id: element.id,
      children: this.mapHierarchicalTreeToStageIndexElementModel(element.children)
    }));
  }

  private initialize(): Observable<ProjectStagesTree[]> {
    this.isLoading.next(true);
    this.selectedStageId$.next(null);
    return this.selectedProjectService.selectedProject$.pipe(
      first(),
      map(project => project.id),
      switchMap(projectId =>
        requestWrapper(
          forkJoin([
            this.projectsRequestsService.getStagesTreeWithoutStageMarks(projectId),
            this.projectsRequestsService.getStageIndexes(projectId)
          ])
        )
      ),
      map(([backendTree, indexes]) =>
        isNil(indexes) ? backendTree : sortTreeByStagesIndexes(backendTree, indexes.stages)
      )
    );
  }

  private static swap(store: PlaneTreeNode[], action: StagesTreeChangeElementsParams): PlaneTreeNode[] {
    const fromIndex: number = action.from;
    const toIndex: number = action.to;

    const target: PlaneTreeNode = store[fromIndex];
    const delta: 1 | -1 = toIndex < fromIndex ? -1 : 1;
    for (let i: number = fromIndex; i !== toIndex; i += delta) {
      store[i] = store[i + delta];
    }
    store[toIndex] = target;

    return [...store];
  }

  private static restoreTree(store: PlaneTreeNode[]): ProjectStagesTree[] {
    const roots: Map<string, ProjectStagesTree> = new Map<string, ProjectStagesTree>();
    const nodes: Map<string, ProjectStagesTree> = new Map<string, ProjectStagesTree>();

    for (const planeNode of store) {
      if (!nodes.has(planeNode.id)) {
        const newNode: ProjectStagesTree = {
          id: planeNode.id,
          name: planeNode.name,
          description: planeNode.description,
          cost: planeNode.cost,
          dateRange: {
            start: planeNode.startDate,
            end: planeNode.endDate
          },
          tasksCount: planeNode.tasksCount,
          incomesCount: planeNode.incomesCount,
          expensesCount: planeNode.expensesCount,
          documentsCount: planeNode.documentsCount,
          stageMarksCount: planeNode.stageMarksCount,
          isSpecial: planeNode.isSpecial,
          children: [],
          marks: []
        };

        nodes.set(planeNode.id, newNode);
        if (planeNode.parentId === StagesTreeStorageService.rootSectionName) {
          roots.set(planeNode.id, newNode);
        }
      }
    }

    for (const planeNode of store) {
      if (planeNode.parentId !== StagesTreeStorageService.rootSectionName) {
        const elementInMap: ProjectStagesTree = nodes.get(planeNode.id);
        nodes.get(planeNode.parentId).children.push(elementInMap);
      }
    }

    return Array.from(roots.values());
  }
}
