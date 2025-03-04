import { Component, OnDestroy } from '@angular/core';
import { HeaderFilterModel, ValuePair } from '@app/declarations';
import { WorkingGroupDataService } from '@app/services/working-group-data.service';
import { IHeaderAngularComp } from 'ag-grid-angular';
import { IHeaderParams } from 'ag-grid-community';
import { Observable, Subject } from 'rxjs';
import { map, takeUntil } from 'rxjs/operators';

interface HeaderFilterCellParams extends IHeaderParams, HeaderFilterModel {}

@Component({
  selector: 'app-header-filter-cell',
  templateUrl: './header-filter-cell.component.html',
  styleUrls: ['./header-filter-cell.component.scss']
})
export class HeaderFilterCellComponent implements IHeaderAngularComp, OnDestroy {
  public colId: string;
  public title: string;
  public filterApplied$: Observable<boolean>;
  public isOpen: boolean = false;
  public filterValues$: Observable<ValuePair[]>;
  public filterSelectedValues$: Observable<Set<string>>;

  private readonly unsubscribe$: Subject<void> = new Subject<void>();

  constructor(private readonly workingGroupDataService: WorkingGroupDataService) {}

  public ngOnDestroy(): void {
    this.unsubscribe$.next();
    this.unsubscribe$.complete();
  }

  public agInit(params: HeaderFilterCellParams): void {
    this.colId = params.column.getColId();
    this.title = params.displayName;

    this.filterValues$ = params.values;
    this.filterSelectedValues$ = params.selected;

    this.filterApplied$ = this.filterSelectedValues$.pipe(
      takeUntil(this.unsubscribe$),
      map(selectedValues => selectedValues.size > 0)
    );
  }

  public open(): void {
    this.isOpen = true;
  }

  public close(): void {
    this.isOpen = false;
  }

  public onOverlayDetach(): void {
    this.close();
  }

  public canceled(): void {
    this.close();
  }

  public applied(selectedIds: Set<string>): void {
    this.close();
    switch (this.colId) {
      case 'name':
        this.workingGroupDataService.filterMarksValues$.next(selectedIds);
        break;
      case 'performer':
        this.workingGroupDataService.filterTeamsValues$.next(selectedIds);
        break;
      default:
        return;
    }
  }

  public resetFilter(): void {
    this.applied(new Set());
  }
}
