import { AfterViewInit, Component, OnDestroy, ViewChild } from '@angular/core';
import { MatDialog } from '@angular/material/dialog';
import { ActivatedRoute, Router } from '@angular/router';
import {
  FlatTreeNode,
  FolderModel,
  FolderTreeModel,
  MarkDetailModel,
  MarkEditorDrawerData,
  MarksTreeNodeData,
  PartMarkNodeModel
} from '@app/declarations';
import { MarksTreeSorter, MarksTreeToTreeNodesConverter } from '@app/declarations/classes/common';
import { TreeNode } from '@app/declarations/interfaces/tree-node.interface';
import { DeleteConfirmComponent } from '@app/dialogs';
import { CreateFolderComponent } from '@app/dialogs/create-folder/create-folder.component';
import { MarkEditorComponent } from '@app/drawers/mark-editor';
import { DrawersService } from '@app/features/drawer/services/drawers.service';
import { TreeComponent } from '@app/features/tree/components/tree/tree.component';
import { filterNotNil, filterTruthy, isFakeId, isNonEmptyArray, isNullOrUndefined } from '@app/functions';
import { AlertService } from '@app/services';
import { CurrentMarkState, MarksTreeActions, MarksTreeState } from '@app/stores';
import { Store } from '@ngxs/store';
import { ResizeEvent } from 'angular-resizable-element';
import { BehaviorSubject, combineLatest, Observable, Subscription } from 'rxjs';
import { debounceTime, filter, map, shareReplay, take, withLatestFrom } from 'rxjs/operators';

@Component({
  selector: 'app-directories-marks-page',
  templateUrl: './directories-marks-page.component.html',
  styleUrls: ['./directories-marks-page.component.scss']
})
export class DirectoriesMarksPageComponent implements AfterViewInit, OnDestroy {
  @ViewChild(TreeComponent) public tree: TreeComponent<MarksTreeNodeData>;

  public readonly filterValue$: BehaviorSubject<string> = new BehaviorSubject<string>('');
  public readonly filterOnlyMarkNames$: BehaviorSubject<boolean> = new BehaviorSubject(true);
  private readonly marksTree$: Observable<FolderTreeModel[]> = this.store
    .select(MarksTreeState)
    .pipe(map((marksTree: FolderTreeModel[]) => new MarksTreeSorter().sortFolders(marksTree)));

  public readonly treeDataSource$: Observable<TreeNode<MarksTreeNodeData>[]> = combineLatest([
    this.marksTree$,
    this.filterValue$,
    this.filterOnlyMarkNames$
  ]).pipe(
    map(([folders, filterValue, filterOnlyMarkNames]: [FolderTreeModel[], string, boolean]) =>
      new MarksTreeToTreeNodesConverter().foldersToTreeNodes(folders, null, filterValue, filterOnlyMarkNames)
    )
  );

  public readonly isEmpty$: Observable<boolean> = this.treeDataSource$.pipe(
    map((tree: TreeNode<MarksTreeNodeData>[]) => !isNonEmptyArray(tree))
  );

  public sidebarWidth: number = 1;

  private readonly currentMark$: Observable<MarkDetailModel> = this.store.select(CurrentMarkState).pipe(shareReplay(1));
  private readonly currentMarkId$: Observable<string> = this.currentMark$.pipe(
    filterNotNil(),
    map((mark: MarkDetailModel) => mark.id)
  );

  public readonly isNotMarkSelected$: Observable<boolean> = this.currentMark$.pipe(
    map((mark: MarkDetailModel) => isNullOrUndefined(mark))
  );

  public readonly isLoading$: BehaviorSubject<boolean> = new BehaviorSubject(true);

  private readonly subscription: Subscription = new Subscription();

  constructor(
    private readonly store: Store,
    private readonly dialog: MatDialog,
    private readonly alertService: AlertService,
    private readonly drawersService: DrawersService,
    private readonly router: Router,
    private readonly activatedRoute: ActivatedRoute
  ) {}

  public ngAfterViewInit(): void {
    this.expandSelectedMarkAndScrollTreeToIt();
    this.subscription.add(this.handleCurrentMarkIdChanges());
  }

  public ngOnDestroy(): void {
    this.subscription.unsubscribe();
  }

  public readonly isTreeNodeSelected = (flatTreeNode: FlatTreeNode<MarksTreeNodeData>): Observable<boolean> => {
    return this.currentMarkId$.pipe(map((currentMarkId: string) => currentMarkId === flatTreeNode.id));
  };

  public selectMark(markId: string): void {
    this.currentMark$
      .pipe(
        take(1),
        filter((currentMark: MarkDetailModel) => currentMark?.id !== markId)
      )
      .subscribe(() => {
        this.isLoading$.next(true);
        this.router.navigate([markId], { relativeTo: this.activatedRoute });
      });
  }

  public onResizeEnd(event: ResizeEvent): void {
    this.sidebarWidth = event.rectangle.right;
  }

  public setFilterValue(filterValue: string): void {
    this.filterValue$.next(filterValue);
  }

  public toggleFilterOnlyMarkNames(event: boolean): void {
    this.filterOnlyMarkNames$.next(event);
  }

  public isFakeId(id: string): boolean {
    return isFakeId(id);
  }

  public isLastPartMark(index: number, parentMarkId: string): Observable<boolean> {
    return this.store
      .select(MarksTreeState.getPartMarks(parentMarkId))
      .pipe(map((partMarks: PartMarkNodeModel[]) => partMarks.length - 1 === index));
  }

  public addFolder(parentId: string = null): void {
    const dialogResult$: Observable<FolderModel> = this.dialog
      .open(CreateFolderComponent)
      .afterClosed()
      .pipe(
        filterNotNil(),
        map(folder => {
          return { ...folder, parentId };
        })
      );
    dialogResult$
      .pipe(withLatestFrom(this.store.selectOnce(MarksTreeState.getFolderNames(parentId))))
      .subscribe(([folder, folderNames]: [FolderModel, string[]]) => {
        if (folderNames.includes(folder.name)) {
          this.alertService.error('Папка с таким именем уже существует');
          return;
        }
        this.store.dispatch(new MarksTreeActions.AddFolder(folder.name, parentId));
      });
  }

  public changeFolder(folderId: string, name: string, folderParentId: string): void {
    const folder: FolderModel = {
      id: folderId,
      name,
      parentId: folderParentId
    };
    const dialogResult$: Observable<FolderModel> = this.dialog
      .open(CreateFolderComponent, { data: folder })
      .afterClosed()
      .pipe(filterNotNil());
    dialogResult$
      .pipe(withLatestFrom(this.store.selectOnce(MarksTreeState.getFolderNames(folderParentId))))
      .subscribe(([changedFolder, folderNames]: [FolderModel, string[]]) => {
        if (folderNames.includes(changedFolder.name)) {
          this.alertService.error('Папка с таким именем уже существует');
          return;
        }
        this.store.dispatch(new MarksTreeActions.UpdateFolder(folderId, changedFolder));
      });
  }

  public deleteFolder(folderId: string): void {
    this.dialog
      .open(DeleteConfirmComponent)
      .afterClosed()
      .pipe(filterTruthy())
      .subscribe(() => {
        this.store.dispatch(new MarksTreeActions.DeleteFolder(folderId));
      });
  }

  public addMark(parentFolderId: string): void {
    this.drawersService.open<MarkEditorComponent, MarkEditorDrawerData>(MarkEditorComponent, {
      hasBackdrop: true,
      closeOnBackdropClick: true,
      float: 'right',
      data: {
        markId: null,
        folderId: parentFolderId
      }
    });
  }

  public changeMark(markId: string): void {
    this.drawersService.open<MarkEditorComponent, MarkEditorDrawerData>(MarkEditorComponent, {
      hasBackdrop: true,
      closeOnBackdropClick: true,
      float: 'right',
      data: {
        markId,
        folderId: null
      }
    });
  }

  public deleteMark(markId: string): void {
    this.dialog
      .open(DeleteConfirmComponent)
      .afterClosed()
      .pipe(filterTruthy())
      .subscribe(() => {
        this.store.dispatch(new MarksTreeActions.DeleteMark(markId, true));
      });
  }

  public addPartMark(markId: string): void {
    this.store.dispatch(new MarksTreeActions.AddPartMark(markId));
  }

  public deletePartMark(partMarkId: string, markId: string): void {
    this.store.dispatch(new MarksTreeActions.DeletePartMark(partMarkId, markId));
  }

  private handleCurrentMarkIdChanges(): Subscription {
    return this.currentMarkId$.pipe(debounceTime(800)).subscribe(() => {
      this.isLoading$.next(false);
    });
  }

  private expandSelectedMarkAndScrollTreeToIt(): void {
    this.currentMark$
      .pipe(
        take(1),
        filterNotNil(),
        map((mark: MarkDetailModel) => mark.id)
      )
      .subscribe((currentMarkId: string) => {
        this.tree.expandWithParentsById(currentMarkId);
        this.tree.scrollToFirstSelected();
      });
  }
}
