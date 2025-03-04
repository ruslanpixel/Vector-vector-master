import { SelectionModel } from '@angular/cdk/collections';
import { isNullOrUndefined } from '@app/functions';
import { Observable } from 'rxjs';

/**
 * @deprecated
 * delete when cdk updated https://github.com/angular/components/blob/master/src/cdk/tree/control/base-tree-control.ts
 * */
export abstract class BaseTreeControl<T, K = T> {
  public dataNodes: T[];
  public expansionModel: SelectionModel<K> = new SelectionModel<K>(true);
  public trackBy?: (dataNode: T) => K;
  public getLevel: (dataNode: T) => number;
  public isExpandable: (dataNode: T) => boolean;

  public getChildren: (dataNode: T) => Observable<T[]> | T[] | undefined | null;

  protected _trackByValue(value: T | K): K {
    return !isNullOrUndefined(this.trackBy) ? this.trackBy(value as T) : (value as K);
  }

  public abstract getDescendants(dataNode: T): T[];

  public abstract expandAll(): void;

  public toggle(dataNode: T): void {
    this.expansionModel.toggle(this._trackByValue(dataNode));
  }

  public expand(dataNode: T): void {
    this.expansionModel.select(this._trackByValue(dataNode));
  }

  public collapse(dataNode: T): void {
    this.expansionModel.deselect(this._trackByValue(dataNode));
  }

  public isExpanded(dataNode: T): boolean {
    return this.expansionModel.isSelected(this._trackByValue(dataNode));
  }

  public toggleDescendants(dataNode: T): void {
    this.expansionModel.isSelected(this._trackByValue(dataNode))
      ? this.collapseDescendants(dataNode)
      : this.expandDescendants(dataNode);
  }

  public collapseAll(): void {
    this.expansionModel.clear();
  }

  public expandDescendants(dataNode: T): void {
    const toBeProcessed: T[] = [dataNode];
    toBeProcessed.push(...this.getDescendants(dataNode));
    this.expansionModel.select(...toBeProcessed.map(value => this._trackByValue(value)));
  }

  public collapseDescendants(dataNode: T): void {
    const toBeProcessed: T[] = [dataNode];
    toBeProcessed.push(...this.getDescendants(dataNode));
    this.expansionModel.deselect(...toBeProcessed.map(value => this._trackByValue(value)));
  }
}
