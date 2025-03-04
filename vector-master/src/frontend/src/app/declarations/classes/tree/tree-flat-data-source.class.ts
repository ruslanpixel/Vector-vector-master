import { CollectionViewer, DataSource, ListRange, SelectionChange } from '@angular/cdk/collections';
import { BehaviorSubject, merge, Observable } from 'rxjs';
import { switchMap, take } from 'rxjs/operators';

import { FlatTreeControl } from './flat-tree-control.class';
import { TreeFlattener } from './tree-flattener.class';

export class TreeFlatDataSource<TreeNodeT, FlatTreeNodeT> extends DataSource<FlatTreeNodeT> {
  private readonly flattenedData$: BehaviorSubject<FlatTreeNodeT[]> = new BehaviorSubject([]);

  private readonly expandedData$: BehaviorSubject<FlatTreeNodeT[]> = new BehaviorSubject([]);

  private readonly data$: BehaviorSubject<TreeNodeT[]> = new BehaviorSubject<TreeNodeT[]>(this.initialData);

  constructor(
    private readonly treeControl: FlatTreeControl<FlatTreeNodeT, string>,
    private readonly treeFlattener: TreeFlattener<TreeNodeT, FlatTreeNodeT>,
    private readonly initialData: TreeNodeT[] = []
  ) {
    super();
  }

  public getData(): Observable<TreeNodeT[]> {
    return this.data$;
  }

  public getFlattenedData(): Observable<FlatTreeNodeT[]> {
    return this.flattenedData$;
  }

  public getExpandedData(): Observable<FlatTreeNodeT[]> {
    const changes: [Observable<SelectionChange<string>>, Observable<FlatTreeNodeT[]>] = [
      this.treeControl.expansionModel.changed,
      this.flattenedData$
    ];
    return merge(...changes).pipe(
      switchMap(() => this.flattenedData$),
      switchMap((flattenedData: FlatTreeNodeT[]) => {
        this.expandedData$.next(this.treeFlattener.expandFlattenedNodes(flattenedData, this.treeControl));
        return this.expandedData$.pipe(take(1));
      })
    );
  }

  public setData(value: TreeNodeT[]): void {
    this.data$.next(value);
    this.flattenedData$.next(this.treeFlattener.flattenNodes(value));

    this.flattenedData$
      .pipe(take(1))
      .subscribe((flattenedData: FlatTreeNodeT[]) => (this.treeControl.dataNodes = flattenedData));
  }

  public connect(collectionViewer: CollectionViewer): Observable<FlatTreeNodeT[]> {
    const changes: [Observable<ListRange>, Observable<SelectionChange<string>>, Observable<FlatTreeNodeT[]>] = [
      collectionViewer.viewChange,
      this.treeControl.expansionModel.changed,
      this.flattenedData$
    ];
    return merge(...changes).pipe(
      switchMap(() => this.flattenedData$),
      switchMap((flattenedData: FlatTreeNodeT[]) => {
        this.expandedData$.next(this.treeFlattener.expandFlattenedNodes(flattenedData, this.treeControl));
        return this.expandedData$.pipe(take(1));
      })
    );
  }

  public disconnect(): void {
    // not implemented
  }
}
