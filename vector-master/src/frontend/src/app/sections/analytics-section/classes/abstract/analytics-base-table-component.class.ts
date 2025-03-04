import { HostListener, OnDestroy, OnInit } from '@angular/core';
import { LoadingOverlayComponent, NoRowsOverlayComponent } from '@app/shared/components/table-overlays';
import { ColDef, ColumnApi, GridApi, GridReadyEvent, ValueGetterParams } from 'ag-grid-community';
import { Observable, Subject, Subscription } from 'rxjs';

import { BaseRowModel } from '../../models/base-row.model';

export abstract class AnalyticsBaseTableComponent<RowModelT> implements OnInit, OnDestroy {
  protected gridApi: GridApi;
  protected gridColumnApi: ColumnApi;
  protected totalPlannedTime: number = 0;
  protected totalAcceptedActualTime: number = 0;
  protected totalNotAcceptedActualTime: number = 0;
  protected readonly subscription: Subscription = new Subscription();
  public readonly defaultColDef: ColDef = {
    sortable: true,
    unSortIcon: true,
    lockPosition: true,
    icons: {
      sortUnSort: this.getSortIcons('unfold_more'),
      sortAscending: this.getSortIcons('arrow_drop_up'),
      sortDescending: this.getSortIcons('arrow_drop_down')
    },
    headerClass: 'analytics-page-table__header',
    cellClass: 'analytics-page-table__cell'
  };
  public readonly frameworkComponents: unknown = {
    customNoRowsOverlay: NoRowsOverlayComponent,
    customLoadingOverlay: LoadingOverlayComponent
  };
  public readonly noRowsOverlayComponent: string = 'customNoRowsOverlay';
  public readonly loadingOverlayComponent: string = 'customLoadingOverlay';
  public abstract readonly pinnedBottomRowData$: Subject<RowModelT[]>;
  public abstract readonly rowData$: Observable<RowModelT[]>;
  public abstract readonly columnDefinitions: ColDef[];

  protected abstract updateBottomRow(): Subscription;
  protected calculateDeviation(params: ValueGetterParams): string {
    const data: BaseRowModel = params.data;
    const deviation: number = (data.totalAcceptedActualMinutes / data.totalPlannedMinutes) * 100;

    return !Number.isFinite(deviation) ? '-' : deviation.toFixed(1) + '%';
  }

  protected clearTotalTime(): void {
    this.totalPlannedTime = 0;
    this.totalAcceptedActualTime = 0;
    this.totalNotAcceptedActualTime = 0;
  }

  protected textComparator(valueA: string, valueB: string): number {
    const valueALowercase: string = valueA.toLocaleLowerCase();
    const valueBLowercase: string = valueB.toLocaleLowerCase();
    return valueALowercase < valueBLowercase ? -1 : valueALowercase > valueBLowercase ? 1 : 0;
  }
  protected percentageComparator(valueA: string, valueB: string): number {
    const valueAFloat: number = Number.parseFloat(valueA.replace('%', '').replace('-', '0'));
    const valueBFloat: number = Number.parseFloat(valueB.replace('%', '').replace('-', '0'));
    return valueAFloat < valueBFloat ? -1 : valueAFloat > valueBFloat ? 1 : 0;
  }

  @HostListener('window:resize', [])
  public onResizeFitColumns(): void {
    this.gridApi.sizeColumnsToFit();
  }
  public ngOnInit(): void {
    this.subscription.add(this.updateBottomRow());
  }
  public ngOnDestroy(): void {
    this.subscription.unsubscribe();
  }
  public onGridReady(params: GridReadyEvent): void {
    this.gridApi = params.api;
    this.gridColumnApi = params.columnApi;
    this.gridApi.sizeColumnsToFit();
  }
  private getSortIcons(matIconCode: string): string {
    return `<mat-icon class="mat-icon notranslate material-icons">${matIconCode}</mat-icon>`;
  }
}
