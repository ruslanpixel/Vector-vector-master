import { isNullOrUndefined } from '@app/functions';

import { BaseTreeControl } from './base-tree-control.class';

export interface FlatTreeControlOptions<T, K> {
  trackBy?: (dataNode: T) => K;
}

/**
 * @deprecated
 * delete when cdk updated https://github.com/angular/components/blob/master/src/cdk/tree/control/flat-tree-control.ts
 * */
export class FlatTreeControl<T, K = T> extends BaseTreeControl<T, K> {
  constructor(
    public getLevel: (dataNode: T) => number,
    public isExpandable: (dataNode: T) => boolean,
    public options?: FlatTreeControlOptions<T, K>
  ) {
    super();

    if (!isNullOrUndefined(this.options)) {
      this.trackBy = this.options.trackBy;
    }
  }

  public getDescendants(dataNode: T): T[] {
    const startIndex: number = this.dataNodes.indexOf(dataNode);
    const results: T[] = [];

    for (
      let i: number = startIndex + 1;
      i < this.dataNodes.length && this.getLevel(dataNode) < this.getLevel(this.dataNodes[i]);
      i++
    ) {
      results.push(this.dataNodes[i]);
    }
    return results;
  }

  public expandAll(): void {
    this.expansionModel.select(...this.dataNodes.map(node => this._trackByValue(node)));
  }
}
