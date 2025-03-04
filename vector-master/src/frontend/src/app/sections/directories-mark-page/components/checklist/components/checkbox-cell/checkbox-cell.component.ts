import { Component, Input, OnDestroy, OnInit } from '@angular/core';
import { FormControl } from '@angular/forms';
import { CheckListModel, ChecklistRole, Reducer } from '@app/declarations';
import { filterNotNil, isNullOrUndefined } from '@app/functions';
import { ICellRendererParams } from 'ag-grid-community';
import { Observable, Subscription } from 'rxjs';
import { debounceTime } from 'rxjs/operators';

import { ChecklistStorageService } from '../../services/checklist-storage.service';

@Component({
  selector: 'app-checkbox-cell',
  templateUrl: './checkbox-cell.component.html',
  styleUrls: ['./checkbox-cell.component.scss']
})
export class CheckboxCellComponent implements OnInit, OnDestroy {
  @Input() public rowParams: ICellRendererParams;

  public isEditing$: Observable<boolean> = this.checklistStorageService.isEditing$;
  public checkbox: FormControl = new FormControl();

  private readonly subscription: Subscription = new Subscription();

  constructor(private readonly checklistStorageService: ChecklistStorageService) {}

  public ngOnInit(): void {
    if (isNullOrUndefined(this.rowParams)) {
      return;
    }

    this.checkbox.setValue(this.rowParams.value);
    this.subscription.add(this.handleIsEditingChanges()).add(this.handleCheckBoxValueChanges());
  }

  public ngOnDestroy(): void {
    this.subscription.unsubscribe();
  }

  private handleIsEditingChanges(): Subscription {
    return this.checklistStorageService.isEditing$.subscribe(isEditing => {
      if (isEditing) {
        this.checkbox.enable();
      } else {
        this.checkbox.disable();
      }
    });
  }

  private handleCheckBoxValueChanges(): Subscription {
    return this.checkbox.valueChanges.pipe(debounceTime(300), filterNotNil()).subscribe((value: boolean) => {
      const reducer: Reducer<CheckListModel> = (storage: CheckListModel): CheckListModel => {
        storage.items = storage.items.map(storageItem => {
          if (storageItem.id === this.rowParams.data.itemId) {
            const insperctorIndex: number = storage.inspectorOrder.indexOf(
              this.rowParams.colDef.field as ChecklistRole
            );
            const inspectors: boolean[] = [...storageItem.inspectors];
            inspectors[insperctorIndex] = value;
            return {
              ...storageItem,
              inspectors
            };
          }
          return storageItem;
        });
        return storage;
      };
      this.checklistStorageService.actions$.next(reducer);
    });
  }
}
