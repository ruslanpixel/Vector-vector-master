import { isNullOrUndefined } from '@app/functions';
import { Observable } from 'rxjs';
import { take } from 'rxjs/operators';

import { FlatTreeControl } from './flat-tree-control.class';

export class TreeFlattener<TreeItemT, FlatTreeItemT> {
  constructor(
    public transformFunction: (node: TreeItemT, level: number) => FlatTreeItemT,
    public getLevel: (node: FlatTreeItemT) => number,
    public isExpandable: (node: FlatTreeItemT) => boolean,
    public getChildren: (node: TreeItemT) => Observable<TreeItemT[]> | TreeItemT[] | undefined | null
  ) {}

  public flattenNodes(structuredData: TreeItemT[]): FlatTreeItemT[] {
    const resultNodes: FlatTreeItemT[] = [];
    structuredData.forEach(node => this.flattenNode(node, 0, resultNodes, []));
    return resultNodes;
  }

  public expandFlattenedNodes(
    nodes: FlatTreeItemT[],
    treeControl: FlatTreeControl<FlatTreeItemT, string>
  ): FlatTreeItemT[] {
    const results: FlatTreeItemT[] = [];
    const currentExpand: boolean[] = [];
    currentExpand[0] = true;

    nodes.forEach(node => {
      let expand: boolean = true;
      for (let i: number = 0; i <= this.getLevel(node); i++) {
        expand = expand && currentExpand[i];
      }
      if (expand) {
        results.push(node);
      }
      if (this.isExpandable(node)) {
        currentExpand[this.getLevel(node) + 1] = treeControl.isExpanded(node);
      }
    });
    return results;
  }

  private flattenNode(
    node: TreeItemT,
    level: number,
    resultNodes: FlatTreeItemT[],
    parentMap: boolean[]
  ): FlatTreeItemT[] {
    const flatNode: FlatTreeItemT = this.transformFunction(node, level);
    resultNodes.push(flatNode);

    if (this.isExpandable(flatNode)) {
      const childrenNodes: TreeItemT[] | Observable<TreeItemT[]> = this.getChildren(node);
      if (!isNullOrUndefined(childrenNodes)) {
        if (Array.isArray(childrenNodes)) {
          this.flattenChildren(childrenNodes, level, resultNodes, parentMap);
        } else {
          childrenNodes.pipe(take(1)).subscribe(children => {
            this.flattenChildren(children, level, resultNodes, parentMap);
          });
        }
      }
    }
    return resultNodes;
  }

  private flattenChildren(
    children: TreeItemT[],
    level: number,
    resultNodes: FlatTreeItemT[],
    parentMap: boolean[]
  ): void {
    children.forEach((child, index) => {
      const childParentMap: boolean[] = parentMap.slice();
      childParentMap.push(index !== children.length - 1);
      this.flattenNode(child, level + 1, resultNodes, childParentMap);
    });
  }
}
