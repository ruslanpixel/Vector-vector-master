import { ChangeDetectionStrategy, Component, EventEmitter, Input, Output } from '@angular/core';
import { Column } from '@app/declarations';

@Component({
  selector: 'app-table-columns-selector',
  templateUrl: './table-columns-selector.component.html',
  styleUrls: ['./table-columns-selector.component.scss'],
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class TableColumnsSelectorComponent {
  @Input()
  public readonly columns: Column[];
  @Input()
  public readonly columnsVisibilityMap: Map<string, boolean>;

  @Output()
  public setDefaultColumnsVisibility: EventEmitter<void> = new EventEmitter();
  @Output()
  public saveColumnsVisibilityToLocalStorage: EventEmitter<void> = new EventEmitter();

  public readonly disabledColumnSelectors: string[] = ['taskCol', 'employeeCol'];

  public tableColumnsSelectorOverlayIsVisible: boolean = false;

  public openColumnsSelectorDialog(): void {
    this.tableColumnsSelectorOverlayIsVisible = true;
  }

  public resetColumnsVisibility(): void {
    this.setDefaultColumnsVisibility.emit();
  }

  public onChangeVisibility(columnName: string, value: boolean): void {
    this.columnsVisibilityMap.set(columnName, value);
    this.saveColumnsVisibilityToLocalStorage.emit();
  }

  public close(): void {
    this.tableColumnsSelectorOverlayIsVisible = false;
  }
  public onOverlayDetach(): void {
    this.close();
  }
}
