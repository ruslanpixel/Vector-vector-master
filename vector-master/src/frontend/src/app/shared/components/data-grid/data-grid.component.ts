import { ChangeDetectionStrategy, Component, EventEmitter, HostListener, Input, Output } from '@angular/core';
import { DataGridManipulator } from '@app/declarations/classes/common';
import { isNullOrUndefined } from '@app/functions';
import { GridReadyEvent } from 'ag-grid-community';

@Component({
  selector: 'app-data-grid',
  templateUrl: './data-grid.component.html',
  styleUrls: ['./data-grid.component.scss'],
  changeDetection: ChangeDetectionStrategy.OnPush
})
/** @deprecated use pupa datagrid */
export class DataGridComponent<rowDataT> {
  @Output() public rowClicked: EventEmitter<unknown> = new EventEmitter<unknown>();
  @Output() public columnMoved: EventEmitter<unknown> = new EventEmitter<unknown>();
  @Output() public rowDragEnd: EventEmitter<unknown> = new EventEmitter<unknown>();
  @Output() public rowDragLeave: EventEmitter<unknown> = new EventEmitter<unknown>();

  @Input() public manipulator: DataGridManipulator<rowDataT>;

  public get themeClass(): string {
    return `data-grid-theme-${this.manipulator.config.theme} ${this.manipulator.additionalClassName}`;
  }

  @HostListener('window:resize')
  public processWindowResizeEvent(): void {
    this.manipulator.normalizeGrid();
  }

  public handleEvent(emitter: string, data: unknown): void {
    const eventEmitter: EventEmitter<unknown> = this[emitter];
    if (isNullOrUndefined(eventEmitter)) {
      return;
    }
    eventEmitter.emit(data);
  }

  public gridReadyHandler(gridReadyEvent: GridReadyEvent): void {
    this.manipulator.gridReady(gridReadyEvent.api);
  }
}
