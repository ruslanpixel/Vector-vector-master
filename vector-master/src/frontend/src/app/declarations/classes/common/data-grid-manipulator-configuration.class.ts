import { ColDef, GetRowNodeIdFunc, GridOptions, IDatasource } from 'ag-grid-community';

import { DataGridDomLayout, DataGridTheme } from '../../enums';
import { DataGridManipulatorConfigurationData } from '../../interfaces';

export class DataGridManipulatorConfiguration<rowDataT> implements DataGridManipulatorConfigurationData {
  public initialColumnDefs: ColDef[] = [];
  public initialRowData: rowDataT[] = [];

  public showColumnSettings: boolean;
  public initialRowDataSource: IDatasource;
  public sizeColumnsToFit: boolean = false;
  public rowsAutoheight: boolean = false;
  public theme: DataGridTheme = DataGridTheme.Calendar;
  public domLayout: DataGridDomLayout = DataGridDomLayout.Normal;
  public gridOptions: GridOptions = {
    rowSelection: 'single',
    deltaRowDataMode: true,
    defaultColDef: {
      sortable: false,
      unSortIcon: false
    }
  };

  public gridReadyCallback: () => void = null;
  public rowDataUpdatedCallback: (previousRowsCount: number, currentRowsCount: number) => void = null;

  constructor(config: Partial<DataGridManipulatorConfigurationData>) {
    Object.assign(this, config);
  }

  public rowTrackByFn: GetRowNodeIdFunc = (data: rowDataT): string => {
    return data.hasOwnProperty('id') ? data['id'] : String(data);
  };
}
