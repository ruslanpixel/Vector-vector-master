import { AfterViewInit, Component, OnDestroy, TemplateRef, ViewChild } from '@angular/core';
import { ChecklistRole, DataGridColDef, DataGridTheme, DirectoriesChecklistDataRow } from '@app/declarations';
import { DataGridManipulator, DataGridManipulatorConfiguration } from '@app/declarations/classes/common';
import { DataGridTemplateRendererComponent } from '@app/shared/components/data-grid/renderers';
import { RowNode } from 'ag-grid-community';
import { Observable, Subscription } from 'rxjs';
import { map, shareReplay } from 'rxjs/operators';

import { SelectedMarkService } from '../../services/selected-mark.service';
import { ChecklistStorageService } from './services/checklist-storage.service';

@Component({
  selector: 'app-checklist',
  templateUrl: './checklist.component.html',
  styleUrls: ['./checklist.component.scss'],
  providers: [ChecklistStorageService]
})
export class ChecklistComponent implements AfterViewInit, OnDestroy {
  @ViewChild('actionCell', { static: false }) public actionCellRef: TemplateRef<HTMLElement>;
  @ViewChild('textCell', { static: false }) public textCellRef: TemplateRef<HTMLElement>;
  @ViewChild('inspectorCell', { static: false }) public inspectorCellRef: TemplateRef<HTMLElement>;

  public readonly dataGridManipulator: DataGridManipulator<DirectoriesChecklistDataRow> = new DataGridManipulator(
    new DataGridManipulatorConfiguration({
      theme: DataGridTheme.Checklists,
      sizeColumnsToFit: true,
      gridOptions: {
        immutableData: true,
        headerHeight: 40,
        rowHeight: 88,
        suppressDragLeaveHidesColumns: true,
        rowDragManaged: true,
        animateRows: true,
        suppressHorizontalScroll: true
      },
      gridReadyCallback: (): void => this.gridReadyHandler(),
      rowDataUpdatedCallback: (prevRowsCount: number, currentRowsCount: number): void =>
        this.rowDataUpdatedHandler(prevRowsCount, currentRowsCount)
    })
  );

  public readonly rowData$: Observable<DirectoriesChecklistDataRow[]> = this.checklistStorageService.data$.pipe(
    map(checklist =>
      checklist.items.map(item => {
        const checklistItem: DirectoriesChecklistDataRow = {
          id: item.id,
          itemId: item.id,
          text: item.name,
          teamLeader: false,
          projectManager: false
        };
        checklist.inspectorOrder.forEach((inspector, index) => {
          checklistItem[inspector] = item.inspectors[index];
        });
        return checklistItem;
      })
    ),
    shareReplay(1)
  );

  private readonly subscription: Subscription = new Subscription();

  constructor(
    public readonly checklistStorageService: ChecklistStorageService,
    public readonly selectedMarkService: SelectedMarkService
  ) {}

  public ngAfterViewInit(): void {
    this.setColDefs();
    this.subscription.add(this.handleRowsDataChanges());
  }

  public ngOnDestroy(): void {
    this.subscription.unsubscribe();
  }

  public gridReadyHandler(): void {
    this.subscription.add(this.handleChecklistDataChanges()).add(this.handleIsEditiongChanges());
  }

  public rowDataUpdatedHandler(prevRowsCount: number, currentRowsCount: number): void {
    if (prevRowsCount >= currentRowsCount) {
      return;
    }
    this.dataGridManipulator.selectRow(currentRowsCount - 1);
  }

  public columnMovedHandler(arg: any): void {
    const inspector: ChecklistRole = arg.column.colId;
    const newIndex: number = arg.toIndex;
    this.checklistStorageService.swapColumns(inspector, newIndex);
  }

  public rowDragEndHandler(arg: any): void {
    this.swapRows(arg);
  }

  public rowDragLeaveHandler(arg: any): void {
    this.swapRows(arg);
  }

  private swapRows(arg: any): void {
    const row: RowNode = arg.node;
    const newIndex: number = row.rowIndex;
    const itemId: string = row.data.itemId;
    this.checklistStorageService.swapRows(itemId, newIndex);
  }

  private handleChecklistDataChanges(): Subscription {
    return this.checklistStorageService.data$.subscribe(checklist => {
      checklist.inspectorOrder.forEach((inspector, index) => {
        this.dataGridManipulator.columnApi.moveColumn(inspector, index + this.checklistStorageService.pinnedColsCount);
      });
    });
  }

  private handleIsEditiongChanges(): Subscription {
    return this.checklistStorageService.isEditing$.subscribe(isEditing => {
      this.dataGridManipulator.gridApi.setSuppressRowDrag(!isEditing);
      this.dataGridManipulator.columnApi.setColumnVisible('action', isEditing);
      this.dataGridManipulator.setAdditionalClassName(isEditing ? 'can-edit' : '');
    });
  }

  private handleRowsDataChanges(): Subscription {
    return this.rowData$.subscribe((rowData: DirectoriesChecklistDataRow[]) =>
      this.dataGridManipulator.setRowData(rowData)
    );
  }

  private setColDefs(): void {
    const columnDefinitions: DataGridColDef[] = [
      {
        colId: 'action',
        headerName: '',
        field: 'action',
        width: 40,
        cellRendererFramework: DataGridTemplateRendererComponent,
        cellRendererParams: {
          templateRef: this.actionCellRef
        },
        hide: true,
        isAvailableInSettings: false,
        lockPosition: true
      },
      {
        colId: 'text',
        headerName: 'Проверять',
        field: 'text',
        cellRendererFramework: DataGridTemplateRendererComponent,
        cellRendererParams: {
          templateRef: this.textCellRef
        },
        rowDrag: true,
        isAvailableInSettings: false,
        lockPosition: true
      },
      {
        colId: 'Teamleader',
        headerName: 'Руководитель подразделения',
        field: 'Teamleader',
        headerClass: 'draggable-header-cell',
        width: 40,
        cellRendererFramework: DataGridTemplateRendererComponent,
        cellRendererParams: {
          templateRef: this.inspectorCellRef
        },
        isAvailableInSettings: false
      },
      {
        colId: 'ProjectManager',
        headerName: 'ГИП',
        field: 'ProjectManager',
        headerClass: 'draggable-header-cell',
        width: 40,
        cellRendererFramework: DataGridTemplateRendererComponent,
        cellRendererParams: {
          templateRef: this.inspectorCellRef
        },
        isAvailableInSettings: false
      }
    ];
    this.dataGridManipulator.setColDefs(columnDefinitions);
  }
}
