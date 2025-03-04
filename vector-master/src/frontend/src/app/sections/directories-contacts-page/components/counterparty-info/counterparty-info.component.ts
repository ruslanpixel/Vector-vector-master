import { ChangeDetectionStrategy, Component, Input, OnChanges, SimpleChanges } from '@angular/core';
import { MatDialog } from '@angular/material/dialog';
import { CounterPartModel } from '@app/declarations';
import { EditImageDialogComponent } from '@app/dialogs/edit-image-dialog/edit-image-dialog.component';
import { filterNotNil, isNullOrUndefined } from '@app/functions';
import { CounterpartiesActions, CounterpartiesState } from '@app/stores';
import { Store } from '@ngxs/store';
import { BehaviorSubject } from 'rxjs';

@Component({
  selector: 'app-counterparty-info',
  templateUrl: './counterparty-info.component.html',
  styleUrls: ['./counterparty-info.component.scss'],
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class CounterpartyInfoComponent implements OnChanges {
  @Input() public counterpartyId: string;

  public readonly selectedCounterparty$: BehaviorSubject<CounterPartModel> = new BehaviorSubject(null);

  constructor(private readonly store: Store, private readonly matDialog: MatDialog) {}

  public ngOnChanges(changes: SimpleChanges): void {
    if (changes.counterpartyId.currentValue !== changes.counterpartyId.previousValue) {
      this.store
        .select(CounterpartiesState.getById(changes.counterpartyId.currentValue))
        .pipe(filterNotNil())
        .subscribe((counterparty: CounterPartModel) => {
          if (counterparty.hasImage && isNullOrUndefined(counterparty.imageUrl)) {
            this.store.dispatch(new CounterpartiesActions.GetImage(counterparty.id));
          }
          this.selectedCounterparty$.next(counterparty);
        });
    }
  }

  public changeCounterpartyImage(counterpartyId: string): void {
    this.matDialog.open(EditImageDialogComponent, {
      data: (file: File) => this.store.dispatch(new CounterpartiesActions.PutImage(counterpartyId, file))
    });
  }

  public deleteCounterpartyImage(counterpartyId: string): void {
    this.store.dispatch(new CounterpartiesActions.DeleteImage(counterpartyId));
  }
}
