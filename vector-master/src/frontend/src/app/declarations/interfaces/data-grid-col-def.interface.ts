import { ColDef } from 'ag-grid-community';

export interface DataGridColDef extends ColDef {
  isAvailableInSettings: boolean;
}
