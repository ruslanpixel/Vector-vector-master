import {
  AfterViewChecked,
  ChangeDetectionStrategy,
  ChangeDetectorRef,
  Component,
  ElementRef,
  Input,
  TemplateRef,
  TrackByFunction,
  ViewChild,
  ViewEncapsulation
} from '@angular/core';
import { TreeFlatDataSource, TreeFlattener } from '@app/declarations/classes/tree';
import { FlatTreeControl } from '@app/declarations/classes/tree/flat-tree-control.class';
import { FlatTreeNode } from '@app/declarations/interfaces/flat-tree-node.interface';
import { TreeNode } from '@app/declarations/interfaces/tree-node.interface';
import { distinctUntilSerializedChanged, filterNotNil, isNullOrUndefined, mapToVoid } from '@app/functions';
import { Observable, of, Subject } from 'rxjs';
import { map, switchMap, take } from 'rxjs/operators';

@Component({
  selector: 'app-tree',
  templateUrl: './tree.component.html',
  styleUrls: ['./tree.component.scss'],
  encapsulation: ViewEncapsulation.Emulated,
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class TreeComponent<DataT> implements AfterViewChecked {
  @ViewChild('treeContainer') public treeContainerRef: ElementRef<HTMLElement>;

  public readonly treeControl: FlatTreeControl<FlatTreeNode<DataT>, string>;
  public readonly dataSource: TreeFlatDataSource<TreeNode<DataT>, FlatTreeNode<DataT>>;

  @Input() public set data(value: TreeNode<DataT>[]) {
    if (!isNullOrUndefined(value)) {
      this.dataSource.setData(value);
    }
  }

  @Input() public nodePaddingLeftPx: number = 24;

  @Input() public treeNodeTemplateRef: TemplateRef<HTMLElement>;

  @Input() public isSelectedFn: (flatTreeNode: FlatTreeNode<DataT>) => Observable<boolean>;

  private readonly rendered$: Subject<void> = new Subject();
  public readonly dataRendered$: Observable<void> = this.rendered$.pipe(
    switchMap(() => this.dataSource.getFlattenedData().pipe(take(1))),
    map((nodes: FlatTreeNode<DataT>[]) => nodes.map((node: FlatTreeNode<DataT>) => node.id)),
    distinctUntilSerializedChanged(),
    mapToVoid()
  );

  constructor(private readonly changeDetectorRef: ChangeDetectorRef) {
    const treeFlattener: TreeFlattener<TreeNode<DataT>, FlatTreeNode<DataT>> = new TreeFlattener(
      this.transformFunction,
      this.getLevel,
      this.isExpandable,
      this.getChildren
    );

    this.treeControl = new FlatTreeControl(this.getLevel, this.isExpandable, {
      trackBy: (flatTreeNode: FlatTreeNode<DataT>) => flatTreeNode.id
    });
    this.dataSource = new TreeFlatDataSource(this.treeControl, treeFlattener);
  }

  public ngAfterViewChecked(): void {
    this.rendered$.next();
  }

  public expandAll(): void {
    this.treeControl.expandAll();
    this.changeDetectorRef.detectChanges();
  }

  public collapseAll(): void {
    this.treeControl.collapseAll();
    this.changeDetectorRef.detectChanges();
  }

  public expandWithParentsById(treeNodeId: string): void {
    this.dataSource
      .getFlattenedData()
      .pipe(
        take(1),
        map((flattenedNodes: FlatTreeNode<DataT>[]) =>
          flattenedNodes.find((node: FlatTreeNode<DataT>) => node.id === treeNodeId)
        ),
        filterNotNil()
      )
      .subscribe((targetNode: FlatTreeNode<DataT>) => {
        this.expandWithParents(targetNode);
      });
  }

  public expandWithParents(node: FlatTreeNode<DataT>): void {
    const parent: FlatTreeNode<DataT> = this.getParent(node);
    this.treeControl.expand(parent);

    if (parent?.level > 0) {
      this.expandWithParents(parent);
    }
    this.changeDetectorRef.detectChanges();
  }

  public scrollToFirstSelected(): void {
    const treeContainer: HTMLElement = this.treeContainerRef.nativeElement;
    if (Object.is(treeContainer.childElementCount, 0)) {
      return;
    }
    requestAnimationFrame(() => {
      for (const node of treeContainer.children) {
        const nodeElement: HTMLElement = node as HTMLElement;
        if (nodeElement.classList.contains('selected')) {
          const containerTopOffsetPx: number = 20;
          treeContainer.scrollTo(0, nodeElement.offsetTop - treeContainer.offsetTop - containerTopOffsetPx);
          return;
        }
      }
    });
  }

  public isNodeSelected(flatTreeNode: FlatTreeNode<DataT>): Observable<boolean> {
    return isNullOrUndefined(this.isSelectedFn) ? of(false) : this.isSelectedFn(flatTreeNode);
  }

  public readonly trackById: TrackByFunction<FlatTreeNode<DataT>> = (_, node: FlatTreeNode<DataT>) => {
    return node.id;
  };

  private readonly transformFunction = (node: TreeNode<DataT>, level: number) => ({
    id: node.id,
    parentId: node.parentId,
    level,
    name: node.name,
    hasChildren: node.children.length > 0,
    data: node.data
  });
  private readonly getLevel = (node: FlatTreeNode<DataT>) => node.level;
  private readonly isExpandable = (node: FlatTreeNode<DataT>) => node.hasChildren;
  private readonly getChildren = (node: TreeNode<DataT>) => node.children;

  private getParent(node: FlatTreeNode<DataT>): FlatTreeNode<DataT> {
    const currentLevel: number = this.treeControl.getLevel(node);

    if (currentLevel < 1) {
      return null;
    }

    const startIndex: number = this.treeControl.dataNodes.indexOf(node) - 1;

    for (let i: number = startIndex; i >= 0; i--) {
      const currentNode: FlatTreeNode<DataT> = this.treeControl.dataNodes[i];

      if (this.treeControl.getLevel(currentNode) < currentLevel) {
        return currentNode;
      }
    }
  }
}
