import { ICellRendererAngularComp } from 'ag-grid-angular';
import { ICellRendererParams } from 'ag-grid-community';

import { CellDataI } from '../interfaces/cell-data.interface';

export class BaseCellComponent<ValueT, RowT> implements ICellRendererAngularComp, CellDataI<ValueT, RowT> {
  public value: ValueT;
  public rowData: RowT;

  public refresh(params: ICellRendererParams): boolean {
    this.value = params.value as ValueT;
    this.rowData = params.data as RowT;
    return true;
  }

  public agInit(params: ICellRendererParams): void {
    this.refresh(params);
  }
}
