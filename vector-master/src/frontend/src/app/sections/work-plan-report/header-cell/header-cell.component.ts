import { Component, EventEmitter, Input, Output } from '@angular/core';
import { Column, SortOrder } from '@app/declarations';

@Component({
  selector: 'app-header-cell',
  templateUrl: './header-cell.component.html',
  styleUrls: ['./header-cell.component.scss']
})
export class HeaderCellComponent {
  public SortOrder: any = SortOrder;
  public get sortOrder(): SortOrder {
    return this.column.sortOrder;
  }

  public set sortOrder(value: SortOrder) {
    this.column.sortOrder = value;
  }

  public get filterApplied(): boolean {
    return this.column.filteredItems.size > 0;
  }

  public isOpen: boolean = false;

  @Input() public column: Column;
  @Input() public hasFilter: boolean;
  @Input() public hasSorting: boolean;

  @Output() public filterChanged: EventEmitter<void> = new EventEmitter();
  @Output() public sortOrderChanged: EventEmitter<SortOrder> = new EventEmitter();

  public open(): void {
    this.isOpen = true;
  }

  public close(): void {
    this.isOpen = false;
  }

  public canceled(): void {
    this.close();
  }

  public onOverlayDetach(): void {
    this.close();
  }

  public applied(selectedIds: Set<string>): void {
    this.close();
    this.column.filteredItems = selectedIds;
    this.filterChanged.emit();
  }

  public resetFilter(): void {
    this.close();
    this.column.filteredItems = new Set<string>();
    this.filterChanged.emit();
  }

  public changeSortOrder(): void {
    this.sortOrder = (this.sortOrder + 1) % 3;
    this.sortOrderChanged.emit(this.sortOrder);
  }
}
