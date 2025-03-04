import { Component, Input, OnDestroy, OnInit } from '@angular/core';
import { FormControl } from '@angular/forms';
import { MatTooltip } from '@angular/material/tooltip';
import { CheckListModel, Reducer } from '@app/declarations';
import { ICellRendererParams } from 'ag-grid-community';
import { Observable, Subscription } from 'rxjs';
import { debounceTime } from 'rxjs/operators';

import { ChecklistStorageService } from '../../services/checklist-storage.service';

@Component({
  selector: 'app-text-cell',
  templateUrl: './text-cell.component.html',
  styleUrls: ['./text-cell.component.scss'],
  providers: [MatTooltip]
})
export class TextCellComponent implements OnInit, OnDestroy {
  @Input() public rowParams: ICellRendererParams;

  public isEditing$: Observable<boolean> = this.checklistStorageService.isEditing$;
  public input: FormControl = new FormControl();
  public value: string = '';

  private readonly subscription: Subscription = new Subscription();

  constructor(private readonly checklistStorageService: ChecklistStorageService) {}

  public ngOnInit(): void {
    this.value = this.rowParams.value;
    this.input.setValue(this.rowParams.value);
    this.subscription.add(this.handleInputValueChanges());
  }

  public ngOnDestroy(): void {
    this.subscription.unsubscribe();
  }

  private handleInputValueChanges(): Subscription {
    return this.input.valueChanges.pipe(debounceTime(300)).subscribe((value: string) => {
      this.value = value;

      const reducer: Reducer<CheckListModel> = (storage: CheckListModel): CheckListModel => {
        storage.items = storage.items.map(storageItem => {
          if (storageItem.id === this.rowParams.data.itemId) {
            storageItem.name = value;
          }
          return storageItem;
        });
        return storage;
      };
      this.checklistStorageService.actions$.next(reducer);
    });
  }
}
