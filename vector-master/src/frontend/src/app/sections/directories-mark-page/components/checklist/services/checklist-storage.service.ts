import { ComponentType } from '@angular/cdk/portal';
import { Injectable, OnDestroy } from '@angular/core';
import { MatDialog } from '@angular/material/dialog';
import { CheckListItemModel, CheckListModel, ChecklistRole, Reducer } from '@app/declarations';
import { ExcelFileLoader, LoadFromExcelComponent } from '@app/dialogs/load-from-excel/load-from-excel.component';
import { isNullOrUndefined } from '@app/functions';
import { notNil } from '@app/functions/rxjs-operators/not-nil';
import { SelectedMarkService } from '@app/sections/directories-mark-page/services/selected-mark.service';
import { AlertService } from '@app/services';
import { MarksRequestsService } from '@app/services/requests/marks-requests.service';
import { CurrentMarkState } from '@app/stores';
import { Store } from '@ngxs/store';
import { Guid } from 'guid-typescript';
import { BehaviorSubject, merge, Observable, Subject } from 'rxjs';
import { filter, first, map, mapTo, scan, shareReplay, switchMap, takeUntil, tap } from 'rxjs/operators';

@Injectable()
export class ChecklistStorageService implements OnDestroy {
  public readonly pinnedColsCount: number = 2;
  public readonly isLoading$: BehaviorSubject<boolean> = new BehaviorSubject<boolean>(true);
  public readonly isEmpty$: BehaviorSubject<boolean> = new BehaviorSubject<boolean>(true);
  public readonly isEditing$: BehaviorSubject<boolean> = new BehaviorSubject<boolean>(false);

  public readonly data$: Observable<CheckListModel>;
  public savedData: CheckListModel;

  public readonly actions$: Subject<Reducer<CheckListModel>> = new Subject<Reducer<CheckListModel>>();

  private readonly unsubscribe$: Subject<void> = new Subject<void>();

  constructor(
    private readonly marksRequestsService: MarksRequestsService,
    private readonly selectedMarkService: SelectedMarkService,
    private readonly alertService: AlertService,
    private readonly dialog: MatDialog,
    private readonly store: Store
  ) {
    const storeCheckList$: Observable<CheckListModel> = this.store
      .select(CurrentMarkState.getCheckList())
      .pipe(map((checkList: CheckListModel) => ({ ...checkList })));

    const emptyData$: Observable<Reducer<CheckListModel>> = storeCheckList$.pipe(
      takeUntil(this.unsubscribe$),
      mapTo((): CheckListModel => ({ inspectorOrder: [], items: [] }))
    );
    const originalData$: Observable<Reducer<CheckListModel>> = storeCheckList$.pipe(
      takeUntil(this.unsubscribe$),
      tap(() => {
        this.isEditing$.next(false);
        this.isLoading$.next(true);
      }),
      map(data => (): CheckListModel => {
        data.items = data.items.map(item => {
          return {
            ...item,
            id: Guid.create().toString()
          };
        });
        return data;
      }),
      tap(() => this.isLoading$.next(false))
    );
    this.data$ = merge(emptyData$, originalData$, this.actions$).pipe(
      scan((storage: CheckListModel, reducer: Reducer<CheckListModel>): CheckListModel => reducer(storage), null),
      tap((checklist: CheckListModel) => this.isEmpty$.next(checklist?.items.length === 0)),
      shareReplay(1)
    );
  }

  public startEditing(): void {
    this.isEditing$.next(true);
    this.data$.pipe(first()).subscribe(checklist => {
      this.savedData = {
        inspectorOrder: checklist.inspectorOrder.slice(),
        items: checklist.items.map(item => ({ ...item }))
      };
    });
  }

  public cancelChanges(): void {
    this.isEditing$.next(false);
    const reducer: Reducer<CheckListModel> = (): CheckListModel => this.savedData;
    this.actions$.next(reducer);
  }

  public save(): void {
    this.data$
      .pipe(first())
      .pipe(
        filter(checklist => {
          const invalidItem: CheckListItemModel = checklist.items.find(item => item.name.trim() === '');
          if (!isNullOrUndefined(invalidItem)) {
            this.alertService.error('Необходимо заполнить все названия');
            return false;
          }
          return true;
        }),
        switchMap(checklist => {
          this.isEditing$.next(false);
          this.savedData = undefined;
          return this.selectedMarkService.selectedItemId$
            .pipe(first())
            .pipe(switchMap(selectedItemId => this.marksRequestsService.putCheckList(selectedItemId, checklist)));
        })
      )
      .subscribe({
        error: (): void => {
          this.alertService.error('Не удалось сохранить чеклист');
          const reducer: Reducer<CheckListModel> = (): CheckListModel => this.savedData;
          this.actions$.next(reducer);
        }
      });
  }

  public addItem(): void {
    const reducer: Reducer<CheckListModel> = (storage: CheckListModel): CheckListModel => {
      storage.items.push({
        id: Guid.create().toString(),
        name: '',
        inspectors: [false, false]
      });
      return storage;
    };
    this.actions$.next(reducer);
  }

  public loadFromExcel(): void {
    this.selectedMarkService.selectedItemId$
      .pipe(first())
      .pipe(
        switchMap(selectedItemId => {
          const loader: ExcelFileLoader<CheckListModel> = (file: File): Observable<CheckListModel> => {
            return this.marksRequestsService.postChecklistFromFile(selectedItemId, file);
          };
          const dialog: ComponentType<LoadFromExcelComponent<CheckListModel>> = LoadFromExcelComponent;
          const afterClose: Observable<CheckListModel> = this.dialog.open(dialog, { data: loader }).afterClosed();
          return afterClose.pipe(notNil());
        })
      )
      .subscribe((checklist: CheckListModel) => {
        const reducer: Reducer<CheckListModel> = (): CheckListModel => {
          checklist.items = checklist.items.map((item: CheckListItemModel) => {
            item.id = Guid.create().toString();
            return item;
          });
          return checklist;
        };
        this.actions$.next(reducer);
      });
  }

  public deleteItem(itemId: string): void {
    const reducer: Reducer<CheckListModel> = (storage: CheckListModel): CheckListModel => {
      storage.items = storage.items.filter(item => item.id !== itemId);
      return storage;
    };
    this.actions$.next(reducer);
  }

  public swapRows(itemId: string, newRowIndex: number): void {
    const reducer: Reducer<CheckListModel> = (storage: CheckListModel): CheckListModel => {
      let oldRowIndex: number;
      const checklistItem: CheckListItemModel = storage.items.find((item, index) => {
        oldRowIndex = index;
        return item.id === itemId;
      });
      storage.items = this.swapData<CheckListItemModel>(oldRowIndex, newRowIndex, checklistItem, storage.items);
      return storage;
    };
    this.actions$.next(reducer);
  }

  public swapColumns(inspector: ChecklistRole, newColumnIndex: number): void {
    this.data$.pipe(first()).subscribe(checklist => {
      newColumnIndex -= this.pinnedColsCount;
      const oldColumnIndex: number = checklist.inspectorOrder.indexOf(inspector);

      if (oldColumnIndex === newColumnIndex) {
        return;
      }

      const reducer: Reducer<CheckListModel> = (storage: CheckListModel): CheckListModel => {
        storage.inspectorOrder = this.swapData<ChecklistRole>(
          oldColumnIndex,
          newColumnIndex,
          inspector,
          storage.inspectorOrder
        );

        storage.items.forEach(item => {
          const inspectorChecked: boolean = item.inspectors[oldColumnIndex];
          item.inspectors = this.swapData<boolean>(oldColumnIndex, newColumnIndex, inspectorChecked, item.inspectors);
        });

        return storage;
      };
      this.actions$.next(reducer);
    });
  }

  public ngOnDestroy(): void {
    this.unsubscribe$.next();
    this.unsubscribe$.complete();
  }

  private swapData<T>(oldIndex: number, newIndex: number, element: T, items: T[]): T[] {
    if (newIndex > oldIndex) {
      for (let i: number = oldIndex; i < newIndex; i++) {
        items[i] = items[i + 1];
      }
    }
    if (newIndex < oldIndex) {
      for (let i: number = oldIndex; i > newIndex; i--) {
        items[i] = items[i - 1];
      }
    }
    items[newIndex] = element;
    return items;
  }
}
