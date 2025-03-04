import { TemplateRef } from '@angular/core';
import { isNullOrUndefined } from '@app/functions';
import {
  DataGridColumnSettingsComponent,
  DataGridTemplateRendererComponent
} from '@app/shared/components/data-grid/renderers';
import { ColDef, ColumnApi, GridApi, IDatasource } from 'ag-grid-community';
import { BehaviorSubject, Subscription } from 'rxjs';

import { DataGridManipulatorConfiguration } from '.';
import { DataGridColDef, DataGridColumnSetting } from '../../interfaces';

export class DataGridManipulator<rowDataT> {
  public gridApi: GridApi;
  public get columnApi(): ColumnApi {
    return this.config.gridOptions?.columnApi;
  }

  public get config(): DataGridManipulatorConfiguration<rowDataT> {
    return this.configuration;
  }

  public readonly columnSettings$: BehaviorSubject<DataGridColumnSetting[]> = new BehaviorSubject<
    DataGridColumnSetting[]
  >([]);

  public additionalClassName: string = '';

  private get isGridReady(): boolean {
    return !isNullOrUndefined(this.gridApi);
  }

  private previousRowsCount: number = 0;
  private currentRowsCount: number = 0;

  private readonly subscription: Subscription = new Subscription();

  private static readonly actionsColId: string = '_actions';

  private static readonly actionsColumn: DataGridColDef = {
    headerName: '',
    sortable: false,
    colId: DataGridManipulator.actionsColId,
    width: 48,
    pinned: 'right',
    suppressMovable: true,
    isAvailableInSettings: false
  };

  constructor(private readonly configuration: DataGridManipulatorConfiguration<rowDataT>) {}

  public gridReady(gridApi: GridApi): void {
    this.gridApi = gridApi;
    if (!isNullOrUndefined(this.config.gridReadyCallback)) {
      this.config.gridReadyCallback();
    }
  }

  public rowDataUpdated(): void {
    if (!isNullOrUndefined(this.config.rowDataUpdatedCallback)) {
      this.config.rowDataUpdatedCallback(this.previousRowsCount, this.currentRowsCount);
    }
  }

  public destroy(): void {
    this.subscription.unsubscribe();
  }

  public selectRow(index: number): void {
    if (!this.isGridReady) {
      return;
    }
    this.gridApi.ensureIndexVisible(index, 'top');
    this.gridApi.selectIndex(index, false, true);
  }

  public setColDefs(colDefs: DataGridColDef[], userActionsCellRef: TemplateRef<HTMLElement> = null): void {
    this.setColumnSettings(colDefs);
    if (this.config.showColumnSettings || !isNullOrUndefined(userActionsCellRef)) {
      colDefs.push(this.getActionsColumn(userActionsCellRef));
    }
    if (!this.isGridReady) {
      this.config.initialColumnDefs = colDefs;
      return;
    }
    this.gridApi.setColumnDefs(colDefs);
  }

  public setRowData(rowData: rowDataT[]): void {
    this.previousRowsCount = this.currentRowsCount;
    this.currentRowsCount = rowData.length;

    if (!this.isGridReady) {
      this.config.gridOptions.rowModelType = 'clientSide';
      this.config.initialRowData = rowData;
      return;
    }
    this.gridApi.setRowData(rowData);
  }

  public setRowDataSource(rowDataSource: IDatasource): void {
    if (!this.isGridReady) {
      this.config.gridOptions.rowModelType = 'infinite';
      this.config.gridOptions.datasource = rowDataSource;
      return;
    }
    this.gridApi.setDatasource(rowDataSource);
  }

  public setAdditionalClassName(className: string): void {
    this.additionalClassName = className;
  }

  public updateColumnSettingsAndSetColumnsVisibility(settings: DataGridColumnSetting[]): void {
    if (!this.isGridReady) {
      return;
    }
    this.columnSettings$.next(settings);

    const visibleColIds: string[] = DataGridManipulator.getVisibleColumnsIds(settings);

    const invisibleColIds: string[] = this.config.gridOptions.columnDefs
      .filter((columnDef: ColDef) => !visibleColIds.includes(columnDef.colId))
      .map((columnDef: ColDef) => columnDef.colId);

    this.columnApi.setColumnsVisible(visibleColIds, true);
    this.columnApi.setColumnsVisible(invisibleColIds, false);
  }

  public normalizeGrid(): void {
    this.makeColumnsFitGridWidth();
    this.normalizeRowHeights();
  }

  private makeColumnsFitGridWidth(): void {
    if (!this.isGridReady) {
      return;
    }
    this.config.sizeColumnsToFit ? this.gridApi.sizeColumnsToFit() : this.gridApi.doLayout();
  }

  private normalizeRowHeights(): void {
    if (!this.isGridReady || !this.config.rowsAutoheight) {
      return;
    }
    this.gridApi.resetRowHeights();
  }

  private setColumnSettings(colDefs: DataGridColDef[]): void {
    if (!this.config.showColumnSettings) {
      return;
    }
    this.columnSettings$.next(
      colDefs.map((colDef: DataGridColDef) => ({
        colId: colDef.colId,
        headerName: colDef.headerName,
        isVisible: !colDef.hide,
        isAvailable: colDef.isAvailableInSettings
      }))
    );
  }

  private getActionsColumn(userActionsCellRef: TemplateRef<HTMLElement> = null): DataGridColDef {
    const actionsColumn: DataGridColDef = DataGridManipulator.actionsColumn;

    if (this.config.showColumnSettings) {
      actionsColumn.headerComponentFramework = DataGridColumnSettingsComponent;
      actionsColumn.headerComponentParams = {
        manipulator: this
      };
    }

    if (!isNullOrUndefined(userActionsCellRef)) {
      actionsColumn.cellRendererFramework = DataGridTemplateRendererComponent;
      actionsColumn.cellRendererParams = {
        templateRef: userActionsCellRef
      };
    }

    return actionsColumn;
  }

  private static getVisibleColumnsIds(settings: DataGridColumnSetting[]): string[] {
    const visibleColIds: string[] = settings.reduce(
      (colIds: string[], currentSetting: DataGridColumnSetting) => {
        if (currentSetting.isVisible) {
          colIds.push(currentSetting.colId);
        }
        return colIds;
      },
      [DataGridManipulator.actionsColId]
    );
    return visibleColIds;
  }
}
