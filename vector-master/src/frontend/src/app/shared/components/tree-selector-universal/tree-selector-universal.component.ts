import { FlatTreeControl } from '@angular/cdk/tree';
import {
  AfterViewChecked,
  Component,
  ElementRef,
  EventEmitter,
  Input,
  Output,
  TemplateRef,
  ViewChild
} from '@angular/core';
import { ControlValueAccessor, NG_VALUE_ACCESSOR } from '@angular/forms';
import { MatTreeFlatDataSource, MatTreeFlattener } from '@angular/material/tree';
import { isNullOrUndefined } from '@app/functions';

/** @deprecated */
export interface HierarchicalTreeNode<T> {
  id: string;
  metadata: T;
  hasCheckbox: boolean;
  isDeactivated: boolean;
  expandedDefault: boolean;
  children: HierarchicalTreeNode<T>[];
}

/** @deprecated */
export interface PlainTreeNode<T> extends HierarchicalTreeNode<T> {
  level: number;
  expandable: boolean;
}

/** @deprecated */
@Component({
  selector: 'app-tree-selector-universal',
  templateUrl: './tree-selector-universal.component.html',
  styleUrls: ['./tree-selector-universal.component.scss'],
  providers: [
    {
      provide: NG_VALUE_ACCESSOR,
      useExisting: TreeSelectorUniversalComponent,
      multi: true
    }
  ]
})
export class TreeSelectorUniversalComponent<T> implements ControlValueAccessor, AfterViewChecked {
  @ViewChild('treeContainer', { read: ElementRef }) public treeContainerRef: ElementRef<HTMLElement>;

  @Input()
  public set tree(value: HierarchicalTreeNode<T>[]) {
    this.dataSource.data = value;
    this.expandNodesWithSelectedChildren();
    this.expandNodesWithExpandedDefault();
  }

  private readonly treeFlattener: MatTreeFlattener<HierarchicalTreeNode<T>, PlainTreeNode<T>>;
  private readonly selectedElements: Set<string> = new Set();

  public readonly treeControl: FlatTreeControl<PlainTreeNode<T>>;
  private scrolled: boolean = false;

  private onChange: Function;

  @Input()
  public itemTemplate: TemplateRef<T>;

  @Input()
  public multiSelect: boolean;

  @Output()
  public nodeSelected: EventEmitter<HierarchicalTreeNode<T>> = new EventEmitter<HierarchicalTreeNode<T>>();

  public dataSource: MatTreeFlatDataSource<HierarchicalTreeNode<T>, PlainTreeNode<T>>;
  public constructor() {
    this.treeFlattener = new MatTreeFlattener(
      this.transformer,
      (node): number => node.level,
      (node): boolean => node.expandable,
      (node): HierarchicalTreeNode<T>[] => node.children
    );

    this.treeControl = new FlatTreeControl(
      (node): number => node.level,
      (node): boolean => node.expandable
    );

    this.dataSource = new MatTreeFlatDataSource(this.treeControl, this.treeFlattener);
  }

  public ngAfterViewChecked(): void {
    if (!this.scrolled) {
      this.scrollToFirstSelected();
    }
  }

  public hasChild = (_: number, node: PlainTreeNode<T>): boolean => node.expandable;

  public changeSelection(node: HierarchicalTreeNode<T>): void {
    if (this.multiSelect) {
      this.isSelected(node.id) ? this.selectedElements.delete(node.id) : this.selectedElements.add(node.id);
    } else {
      this.selectedElements.clear();
      this.selectedElements.add(node.id);
    }

    if (!isNullOrUndefined(this.onChange)) {
      this.onChange(Array.from(this.selectedElements.values()));
    }
    this.nodeSelected.emit(node);
  }

  public isSelected(id: string): boolean {
    return this.selectedElements.has(id);
  }

  public registerOnChange(fn: Function): void {
    this.onChange = fn;
  }

  public registerOnTouched(_: any): void {
    // Not implemented
  }

  public writeValue(selectedItems: string[]): void {
    this.selectedElements.clear();
    selectedItems.forEach(element => this.selectedElements.add(element));
    this.expandNodesWithSelectedChildren();
  }

  private readonly transformer = (node: HierarchicalTreeNode<T>, level: number): PlainTreeNode<T> => {
    return {
      ...node,
      expandable: node.children.length > 0,
      level
    };
  };

  private expandNodesWithExpandedDefault(): void {
    this.treeControl.dataNodes.forEach(node => {
      if (node.expandable && node.expandedDefault) {
        this.treeControl.expand(node);
      }
    });
  }

  private expandNodesWithSelectedChildren(): void {
    const nodesHasSelectedChildren: (nodes: HierarchicalTreeNode<T>[]) => boolean = (
      nodes: HierarchicalTreeNode<T>[]
    ): boolean => {
      return nodes.some(node => this.selectedElements.has(node.id) || nodesHasSelectedChildren(node.children));
    };

    this.treeControl.dataNodes.forEach(node => {
      if (node.expandable && nodesHasSelectedChildren(node.children)) {
        this.treeControl.expand(node);
      }
    });
  }

  private scrollToFirstSelected(): void {
    const treeContainer: HTMLElement = this.treeContainerRef.nativeElement;
    const nodeElements: HTMLCollection = treeContainer.children;
    if (Object.is(nodeElements.length, 0)) {
      return;
    }
    for (let i: number = 0; i < nodeElements.length; i++) {
      const element: HTMLElement = nodeElements.item(i) as HTMLElement;
      if (element.classList.contains('selected')) {
        treeContainer.scrollTo(0, element.offsetTop - treeContainer.offsetTop);
        break;
      }
    }
    this.scrolled = true;
  }
}
