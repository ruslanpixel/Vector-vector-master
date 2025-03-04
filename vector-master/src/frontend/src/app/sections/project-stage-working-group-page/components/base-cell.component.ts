import { CellDataI, WorkingGroupTableRow } from '@app/declarations';
import { ICellRendererAngularComp } from 'ag-grid-angular';
import { ICellRendererParams } from 'ag-grid-community';

export class BaseCellComponent<T> implements ICellRendererAngularComp, CellDataI<T> {
  public value: T;
  public rowData: WorkingGroupTableRow;

  public refresh(params: ICellRendererParams): boolean {
    this.value = params.value as T;
    this.rowData = params.data as WorkingGroupTableRow;
    return true;
  }

  public agInit(params: ICellRendererParams): void {
    this.refresh(params);
  }
}
