import { GetRowNodeIdFunc, GridOptions, IDatasource } from 'ag-grid-community';

import { DataGridDomLayout, DataGridTheme } from '../enums';

export interface DataGridManipulatorConfigurationData {
  showColumnSettings: boolean;
  initialRowDataSource: IDatasource;
  sizeColumnsToFit: boolean;
  rowsAutoheight: boolean;
  theme: DataGridTheme;
  domLayout: DataGridDomLayout;
  gridOptions: GridOptions;
  rowTrackByFn: GetRowNodeIdFunc;
  gridReadyCallback: () => void;
  rowDataUpdatedCallback: (previousRowsCount: number, currentRowsCount: number) => void;
}
