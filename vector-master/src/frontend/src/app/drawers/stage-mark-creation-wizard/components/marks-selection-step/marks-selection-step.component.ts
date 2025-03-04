import { AfterViewInit, ChangeDetectionStrategy, Component, OnDestroy, ViewChild } from '@angular/core';
import {
  Duration,
  FlatTreeNode,
  FolderTreeModel,
  MarkEditorDrawerData,
  MarksTreeNodeData,
  MarkTreeModel,
  PartMarkNodeModel,
  TreeNode
} from '@app/declarations';
import { MarksTreeSorter, MarksTreeToTreeNodesConverter } from '@app/declarations/classes/common';
import { MasterStageMarkModel } from '@app/declarations/models/master-stage-mark.model';
import { MarkEditorComponent } from '@app/drawers/mark-editor';
import { DrawersService } from '@app/features/drawer/services/drawers.service';
import { TreeComponent } from '@app/features/tree/components/tree/tree.component';
import { filterNotNil, filterTruthy, isFakeId, isNonEmptyArray } from '@app/functions';
import { CurrentMasterStageMarkActions, MarksTreeActions, MarksTreeState, MasterStageMarkActions } from '@app/stores';
import { Store } from '@ngxs/store';
import { BehaviorSubject, combineLatest, Observable, Subscription } from 'rxjs';
import {
  debounceTime,
  delayWhen,
  distinctUntilKeyChanged,
  map,
  pairwise,
  shareReplay,
  switchMap,
  take,
  withLatestFrom
} from 'rxjs/operators';

import { StageMarkCreationWizardService } from '../../services';

@Component({
  selector: 'app-marks-selection-step',
  templateUrl: './marks-selection-step.component.html',
  styleUrls: ['./marks-selection-step.component.scss'],
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class MarksSelectionStepComponent implements AfterViewInit, OnDestroy {
  @ViewChild(TreeComponent) public tree: TreeComponent<MarksTreeNodeData>;
  private readonly durationLimitation$: Observable<Duration> = this.stageMarkCreationWizardService.durationLimitation$;

  private readonly masterStageMark$: Observable<MasterStageMarkModel> = this.stageMarkCreationWizardService
    .masterStageMark$;

  public readonly selectedMarksIds$: BehaviorSubject<Set<string>> = new BehaviorSubject(new Set());

  private readonly notAvailableMarkIds$: Observable<string[]> = this.stageMarkCreationWizardService
    .notAvailableMarkIds$;

  private readonly filterValue$: BehaviorSubject<string> = new BehaviorSubject('');
  public readonly filterOnlyMarkNames$: BehaviorSubject<boolean> = new BehaviorSubject(true);

  private readonly subscription: Subscription = new Subscription();

  private readonly marksTree$: Observable<FolderTreeModel[]> = this.store.select(MarksTreeState).pipe(
    filterNotNil(),
    map((marksTree: FolderTreeModel[]) => new MarksTreeSorter().sortFolders(marksTree))
  );

  public readonly treeDataSource$: Observable<TreeNode<MarksTreeNodeData>[]> = combineLatest([
    this.marksTree$,
    this.filterValue$.pipe(debounceTime(300)),
    this.filterOnlyMarkNames$
  ]).pipe(
    map(([folders, filterValue, filterOnlyMarkNames]: [FolderTreeModel[], string, boolean]) =>
      new MarksTreeToTreeNodesConverter().foldersToTreeNodes(folders, null, filterValue, filterOnlyMarkNames)
    ),
    shareReplay(1)
  );

  public readonly isEmpty$: Observable<boolean> = this.treeDataSource$.pipe(
    map((tree: TreeNode<MarksTreeNodeData>[]) => !isNonEmptyArray(tree))
  );

  constructor(
    private readonly stageMarkCreationWizardService: StageMarkCreationWizardService,
    private readonly store: Store,
    private readonly drawersService: DrawersService
  ) {}

  public ngAfterViewInit(): void {
    this.subscription
      .add(this.clearSelectedMarks())
      .add(this.expandNotAvailableMarks())
      .add(this.treeDataRenderedHandler());
  }

  public ngOnDestroy(): void {
    this.subscription.unsubscribe();
  }

  public toggleFilterOnlyMarkNames(event: boolean): void {
    this.filterOnlyMarkNames$.next(event);
  }

  public readonly isMarkSelected = (flatTreeNode: FlatTreeNode<MarksTreeNodeData>): Observable<boolean> => {
    return this.selectedMarksIds$.pipe(map((selectedMarksIds: Set<string>) => selectedMarksIds.has(flatTreeNode.id)));
  };

  public setFilterValue(filterValue: string): void {
    this.filterValue$.next(filterValue);
  }

  public isAvailable(markId: string): Observable<boolean> {
    return this.notAvailableMarkIds$.pipe(
      map((notAvailableMarkIds: string[]) => !notAvailableMarkIds.includes(markId))
    );
  }

  public toggleMark(node: FlatTreeNode<MarksTreeNodeData>): void {
    this.isAvailable(node.id)
      .pipe(
        take(1),
        filterTruthy(),
        switchMap(() => this.durationLimitation$),
        take(1),
        withLatestFrom(this.selectedMarksIds$)
      )
      .subscribe(([dateRange, selectedMarksIds]: [Duration, Set<string>]) => {
        this.store.dispatch([
          new MasterStageMarkActions.ToggleMarks(node.id, node.name, dateRange),
          new CurrentMasterStageMarkActions.Reset()
        ]);
        if (selectedMarksIds.has(node.id)) {
          selectedMarksIds.delete(node.id);
          this.selectedMarksIds$.next(selectedMarksIds);
          return;
        }
        selectedMarksIds.add(node.id);
        this.selectedMarksIds$.next(selectedMarksIds);
      });
  }

  public createMark(parentFolderId: string): void {
    this.drawersService.open<MarkEditorComponent, MarkEditorDrawerData>(MarkEditorComponent, {
      hasBackdrop: true,
      closeOnBackdropClick: true,
      float: 'left',
      data: {
        markId: null,
        folderId: parentFolderId
      }
    });
  }

  public createPartMark(data: MarkTreeModel): void {
    if (!this.isPartMarkCreatingInProgress(data.parts)) {
      this.store.dispatch(new MarksTreeActions.AddPartMark(data.id));
    }
  }

  private isPartMarkCreatingInProgress(parts: PartMarkNodeModel[]): boolean {
    return parts.some((part: PartMarkNodeModel) => isFakeId(part.id));
  }

  private clearSelectedMarks(): Subscription {
    return this.masterStageMark$.pipe(distinctUntilKeyChanged('stageId')).subscribe(() => {
      this.tree.collapseAll();
      this.selectedMarksIds$.next(new Set());
    });
  }

  private expandNotAvailableMarks(): Subscription {
    return this.notAvailableMarkIds$
      .pipe(delayWhen(() => this.tree.dataRendered$))
      .subscribe((notAvailableMarkIds: string[]) => {
        for (const notAvailableMarkId of notAvailableMarkIds) {
          this.tree.expandWithParentsById(notAvailableMarkId);
        }
      });
  }

  private treeDataRenderedHandler(): Subscription {
    return this.tree.dataRendered$
      .pipe(
        switchMap(() => this.filterValue$.pipe(take(1))),
        pairwise()
      )
      .subscribe(([prevValue, currentValue]: [string, string]) => {
        if (currentValue !== '') {
          this.tree.expandAll();
          return;
        }
        if (currentValue === '' && prevValue !== '') {
          this.tree.collapseAll();
        }
      });
  }
}
